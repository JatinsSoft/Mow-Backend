using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.CronJob;
using MealsOnWheels.Data.MowModels;
using Microsoft.EntityFrameworkCore;
using System.Transactions;
using static MealsOnWheels.Data.RequestEnum.RequestEnum;

namespace MealsOnWheels.Data.Repository.CronJob
{
    public class CronJobRepository : MowRepository<MowKitchen>, ICronJobRepository
    {
        private readonly MowContext _context;
        public CronJobRepository(MowContext dbContext) : base(dbContext) => _context = dbContext;

        public async Task<int> AddNewOrderDetails(List<long> id, CancellationToken ct)
        {
            var orderDay = DateTime.Today.AddDays(0);
            return await GenerateOrderDataAsync(id,orderDay, isForecast: false, ct);
        }

        public async Task<int> AddForecastOrderDetails(List<long> id, CancellationToken ct)
        {
            var forecastDay = DateTime.Today.AddDays(1);
            return await GenerateOrderDataAsync(id,forecastDay, isForecast: true, ct);
        }

        public async Task<int> GenerateOrderDataAsync(List<long> ids, DateTime day, bool isForecast, CancellationToken ct)
        {
            int ordersAdded = 0;
            var dayOfWeek = char.ToUpper(day.DayOfWeek.ToString()[0]) + day.DayOfWeek.ToString().Substring(1).ToLower();

            var subscriptions = await (from c in _context.MowClients 
                                       join s in _context.SmartqSubscriptions on c.UserId equals s.ClientId
                                       join si in _context.SmartqSubscriptionItems on s.ClientId equals si.ClientId
                                       join mp in _context.MowMealPrices on si.MealCategory equals mp.MealCategory into mpGroup from mp in mpGroup.DefaultIfEmpty()
                                       join mt in _context.MowMealTypes on new { si.MealCategory, MealId = si.MealTypeId } equals new { mt.MealCategory, mt.MealId }
                                       join ck in _context.MowClientKitchens on c.Id equals ck.MowClientId
                                       join k in _context.MowKitchens on ck.MowKitchenId equals k.Id 
                                       join cr in _context.MowClientRoutes on c.Id equals cr.MowClientId
                                       join ra in _context.MowRoutesDriverAssociations on cr.MowRoutesId equals ra.MowRoutesId
                                       join da in _context.MowDriverAssociations on ra.MowDriverAssociationId equals da.Id
                                       join cd in _context.MowClientDhbs on c.Id equals cd.MowClientId
                                       join d in _context.MowDhbs on cd.MowDhbId equals d.Id
                                       join r in _context.MowRoutes on cr.MowRoutesId equals r.Id
                                       where s.StartDate <= day
                                             && ids.Contains(k.Id)
                                             && (s.EndDate == null || (s.EndDate >= day && c.ExitDate!.Value.TimeOfDay > k.CutoffTime!.Value.TimeOfDay))
                                             && mt.Status == StatusType.ActiveStatus.GetDescription()
                                             && k.Status == StatusType.ActiveStatus.GetDescription()
                                       select new
                                       {
                                           Client = c,
                                           Subscription = s,
                                           SubItem = si,
                                           MealPrice = mp,
                                           MealType = mt,
                                           Kitchen = k,
                                           DriverAssoc = da,
                                           Routes = r,
                                           Dhb = d,
                                       }).ToListAsync(ct);

            if (!subscriptions.Any()) return 0;

            var groupedByClient = subscriptions.GroupBy(x => x.Client.Id);

            List<object> allOrdersToAdd = new();
            List<object> allOrderItemsToAdd = new();

            foreach (var clientGroup in groupedByClient)
            {
                var clientId = clientGroup.First().Client.UserId;
                var kitchen = clientGroup.First().Kitchen;
                var kitchenId = kitchen.KitId;
                var dhbId = clientGroup.First().Dhb.DhbId;
                var routeId = clientGroup.First().Routes.RouteId;
                var driverAssocId = clientGroup.First().DriverAssoc.DaId;
                var orderId = $"{clientId}:{day:yyyy-MM-dd}:{kitchenId}";
                var deliveryPrice = (float?)(clientGroup.First().DriverAssoc.DeliveryCost) ?? 0f;
                float totalItemCost = 0f;
                int itemCounter = 0;

                var clientException = await _context.SmartqExceptions
                    .Where(e => e.ClientId == clientId && e.StartDate <= day && (e.EndDate == null || e.EndDate >= day))
                    .FirstOrDefaultAsync(ct);

                if (clientException?.Status?.ToLower() == "pause") continue;
                List<object> ordersToAdd = new();
                List<object> orderItemsToAdd = new();
                object? order = null;

                // Fetch exception items if there's a non-pause exception
                var exceptionItems = new[] { new { SubItem = (object?)null, MealPrice = (MowMealPrice?)null, MealType = (MowMealType?)null } }.ToList();
                exceptionItems.Clear(); // Clear the dummy item to get an empty list of the correct type
                if (clientException != null && clientException.Status?.ToLower() != "pause")
                {
                    exceptionItems = await (from ei in _context.SmartqExceptionItems
                                            join mp in _context.MowMealPrices on ei.MealCategory equals mp.MealCategory into mpGroup
                                            from mp in mpGroup.DefaultIfEmpty()
                                            join mt in _context.MowMealTypes on new { ei.MealCategory, MealId = ei.MealTypeId } equals new { mt.MealCategory, mt.MealId }
                                            where ei.ClientId == clientId && ei.ExceptionId == clientException.Id
                                            select new
                                            {
                                                SubItem = (object)ei,
                                                MealPrice = mp,
                                                MealType = mt
                                            }).ToListAsync(ct);
                }

                // Use exception items if available, otherwise fall back to subscription items
                var itemsToProcess = exceptionItems.Any()
                      ? exceptionItems
                     : clientGroup.Select(x => new
                      {
                      SubItem = (object?)x.SubItem, 
                      MealPrice = (MowMealPrice?)x.MealPrice, 
                      MealType = (MowMealType?)x.MealType 
                      }).ToList();

                foreach (var item in itemsToProcess)
                {
                    dynamic? subItem = item.SubItem; 
                    if (subItem == null) continue; // Skip if subItem is null
                    var quantityProperty = subItem.GetType().GetProperty(dayOfWeek);
                    if (quantityProperty == null) continue;
                    var quantity = (int?)quantityProperty.GetValue(subItem) ?? 0;
                    if (quantity <= 0) continue;
                    var recipeAmount = item.MealPrice?.RecipeAmount != null ? (float)item.MealPrice.RecipeAmount : 0f;
                    var subsidyAmount = item.MealPrice?.SubsidyAmount != null ? (float)item.MealPrice.SubsidyAmount : 0f;
                    totalItemCost += (recipeAmount - subsidyAmount) * quantity;

                    var baseOrderItemId = $"{orderId}~{item?.MealType?.MealCategory}:{item?.MealType?.MealId}";
                    var orderItemId = $"{baseOrderItemId}:{itemCounter++}";
                    orderItemId = orderItemId.Length > 100 ? orderItemId[..100] : orderItemId;

                    if (isForecast)
                    {
                        if (order == null)
                        {
                            order = new SmartqForecastOrder
                            {
                                OrderId = orderId,
                                ClientId = clientId,
                                KitId = kitchenId,
                                DhbId = dhbId,
                                RouteId = routeId,
                                DriverAssocId = driverAssocId,
                                OrderDate = day.ToString("yyyy-MM-dd"),
                                TimeStamp = DateTime.UtcNow,
                                TotalItemCost = totalItemCost,
                                DeliveryPrice = deliveryPrice
                            };
                        }

                        orderItemsToAdd.Add(new SmartqForecastOrderItem
                        {
                            OrderItemId = orderItemId,
                            OrderId = orderId,
                            ClientId = clientId,
                            KitId = kitchenId,
                            DhbId = dhbId,
                            RouteId = routeId,
                            DriverAssocId = driverAssocId,
                            MealCategory = subItem.MealCategory ?? string.Empty,
                            MealTypeId = subItem.MealTypeId ?? 0,
                            SpecialInstructionIds = subItem.SpecialInstructionIds ?? string.Empty,
                            Details = subItem.Details ?? string.Empty,
                            Quantity = quantity,
                            RecipeAmount = recipeAmount,
                            SubsidyAmount = subsidyAmount,
                            OrderDate = day.ToString("yyyy-MM-dd"),
                            TimeStamp = DateTime.UtcNow
                        });
                    }
                    else
                    {
                        if (order == null)
                        {
                            order = new SmartqOrder
                            {
                                OrderId = orderId,
                                ClientId = clientId,
                                KitId = kitchenId,
                                DhbId = dhbId,
                                RouteId = routeId,
                                DriverAssocId = driverAssocId,
                                OrderDate = day.ToString("yyyy-MM-dd"),
                                TimeStamp = DateTime.UtcNow,
                                TotalItemCost = totalItemCost,
                                DeliveryPrice = deliveryPrice
                            };
                        }

                        orderItemsToAdd.Add(new SmartqOrderItem
                        {
                            OrderItemId = orderItemId,
                            OrderId = orderId,
                            ClientId = clientId,
                            KitId = kitchenId,
                            DhbId = dhbId,
                            RouteId = routeId,
                            DriverAssocId = driverAssocId,
                            MealCategory = subItem.MealCategory ?? string.Empty,
                            MealTypeId = subItem.MealTypeId ?? 0,
                            SpecialInstructionIds = subItem.SpecialInstructionIds ?? string.Empty,
                            Details = subItem.Details ?? string.Empty,
                            Quantity = quantity,
                            RecipeAmount = recipeAmount,
                            SubsidyAmount = subsidyAmount,
                            OrderDate = day.ToString("yyyy-MM-dd"),
                            TimeStamp = DateTime.UtcNow
                        });
                    }
                }

                if (orderItemsToAdd.Any() && order!=null)
                {
                    ordersToAdd.Add(order);

                    var orderIds = new List<string> { orderId };

                    var existingOrderIds = isForecast
                        ? await _context.Set<SmartqForecastOrder>().Where(o => orderIds.Contains(o.OrderId)).Select(o => o.OrderId).ToListAsync(ct)
                        : await _context.Set<SmartqOrder>().Where(o => orderIds.Contains(o.OrderId)).Select(o => o.OrderId).ToListAsync(ct);
                    if (!existingOrderIds.Contains(orderId))
                    {
                        allOrdersToAdd.AddRange(ordersToAdd);
                        allOrderItemsToAdd.AddRange(orderItemsToAdd);
                        ordersAdded++;
                    }
                }
            }

            if (allOrdersToAdd.Any() && allOrderItemsToAdd.Any())
            {
               await SaveOrderDataWithTransactionAsync(allOrdersToAdd, allOrderItemsToAdd, isForecast, ct);
            }

            return ordersAdded;
        }
        private async Task SaveOrderDataWithTransactionAsync(List<object> orders, List<object> items, bool isForecast, CancellationToken ct)
        {
            const int batchSize = 1000;

            _context.ChangeTracker.AutoDetectChangesEnabled = false;

            await using var transaction = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                for (int i = 0; i < orders.Count; i += batchSize)
                {
                    var batch = orders.Skip(i).Take(batchSize).ToList();
                    if (isForecast)
                        _context.Set<SmartqForecastOrder>().AddRange(batch.Cast<SmartqForecastOrder>());
                    else
                        _context.Set<SmartqOrder>().AddRange(batch.Cast<SmartqOrder>());

                    await _context.SaveChangesAsync(ct);
                }

                // Save items in batches
                for (int i = 0; i < items.Count; i += batchSize)
                {
                    var batch = items.Skip(i).Take(batchSize).ToList();
                    if (isForecast)
                        _context.Set<SmartqForecastOrderItem>().AddRange(batch.Cast<SmartqForecastOrderItem>());
                    else
                        _context.Set<SmartqOrderItem>().AddRange(batch.Cast<SmartqOrderItem>());

                    await _context.SaveChangesAsync(ct);
                }
                await transaction.CommitAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync(ct);
                var ids = isForecast
                    ? string.Join(", ", orders.Cast<SmartqForecastOrder>().Select(o => o.OrderId))
                    : string.Join(", ", orders.Cast<SmartqOrder>().Select(o => o.OrderId));

                throw new InvalidOperationException($"Transaction failed saving {(isForecast ? "forecast" : "regular")} orders. IDs: {ids}. Error: {ex.InnerException?.Message ?? ex.Message}", ex);
            }
            finally
            {
                _context.ChangeTracker.AutoDetectChangesEnabled = true;
            }
        }

    }
}