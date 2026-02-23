using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Report;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.ReportData.DriverList;
using MealsOnWheels.Shared.DTO.ReportData.LabelList;
using MealsOnWheels.Shared.DTO.ReportData.TrayList;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using static MealsOnWheels.Shared.CommonHelper.AppConstants;
using static MealsOnWheels.Shared.Enums.Enum;
using Column = MealsOnWheels.Shared.CommonHelper.AppConstants.Column;

namespace MealsOnWheels.Data.Repository.Report
{
    public class ReportRepository : MowRepository<MowKitchen>, IReportRepository
    {
        private readonly MowContext _context;

        public ReportRepository(MowContext dbContext) : base(dbContext) => _context = dbContext;


        private async Task<List<Query>> GetBase(bool isFutureDate, bool isTomorrow, bool isMonth, TrayListRequest listRequest, string fromDate, string toDate, CancellationToken ct)
        {
            List<Query> baseData = null;
            var cutOff = _context.MowKitchens.Where(x => x.KitId == listRequest.KitchenId).Select(x => x.CutoffTime).FirstOrDefault();
            var forecastCutOff = _context.MowKitchens.Where(x => x.KitId == listRequest.KitchenId).Select(x => x.ForecastCutoffTime).FirstOrDefault();
            if (isTomorrow)
            {
                if (DateTime.Now.TimeOfDay > forecastCutOff.Value.TimeOfDay)
                {
                    baseData = await (from m in _context.MowKitchens
                                      join mr in _context.MowRoutesKitchens on m.Id equals mr.MowKitchenId into mrj
                                      from mr in mrj.DefaultIfEmpty()
                                      join r in _context.MowRoutes on mr.MowRoutesId equals r.Id into rj
                                      from r in rj.DefaultIfEmpty()
                                      join oi in _context.SmartqForecastOrderItems on r.RouteId equals oi.RouteId into oij
                                      from oi in oij.DefaultIfEmpty()
                                      join mt in _context.MowMealTypes on oi.MealTypeId equals mt.MealId into mtj
                                      from mt in mtj.DefaultIfEmpty()
                                      where m.KitId == listRequest.KitchenId
                                      && string.Compare(oi.OrderDate, fromDate) >= 0
                                      && string.Compare(oi.OrderDate, toDate) <= 0
                                      select new Query
                                      {
                                          RouteName = r.RouteName,
                                          MealCategory = oi.MealCategory,
                                          MealName = mt.MealName,
                                          OrderDate = oi.OrderDate,
                                          Quantity = oi.Quantity
                                      }).ToListAsync(ct);
                }
                else
                {
                    var fromDateParam = new MySqlParameter("@fromDate", fromDate);
                    var toDateParam = new MySqlParameter("@toDate", toDate);
                    var kitIdParam = new MySqlParameter("@kitId", listRequest.KitchenId);

                    var result = await _context
                        .Database.ExecuteSqlRawAsync(MealName.TrayLisySpCall.GetDescription(), kitIdParam, fromDateParam, toDateParam);
                    Task.Delay(2000, ct).Wait(ct); // Simulate delay for async operation

                    baseData = await (from m in _context.MowKitchens
                                      join mr in _context.MowRoutesKitchens on m.Id equals mr.MowKitchenId into mrj
                                      from mr in mrj.DefaultIfEmpty()
                                      join r in _context.MowRoutes on mr.MowRoutesId equals r.Id into rj
                                      from r in rj.DefaultIfEmpty()
                                      join oi in _context.Traylist_Order_Item_Custom_dates on r.RouteId equals oi.RouteId into oij
                                      from oi in oij.DefaultIfEmpty()
                                      join mt in _context.MowMealTypes on oi.MealTypeId equals mt.MealId into mtj
                                      from mt in mtj.DefaultIfEmpty()
                                      where m.KitId == listRequest.KitchenId
                                      && string.Compare(oi.OrderDate, fromDate) >= 0
                                      && string.Compare(oi.OrderDate, toDate) <= 0
                                      select new Query
                                      {
                                          RouteName = r.RouteName,
                                          MealCategory = oi.MealCategory,
                                          MealName = mt.MealName,
                                          OrderDate = oi.OrderDate,
                                          Quantity = oi.Quantity
                                      }).ToListAsync(ct);
                }

            }
            else if(isFutureDate)
            {
                var fromDateParam = new MySqlParameter("@fromDate", fromDate);
                var toDateParam = new MySqlParameter("@toDate", toDate);
                var kitIdParam = new MySqlParameter("@kitId", listRequest.KitchenId);

                var result = await _context
                    .Database.ExecuteSqlRawAsync(MealName.TrayLisySpCall.GetDescription(), kitIdParam, fromDateParam, toDateParam);
                Task.Delay(2000, ct).Wait(ct); // Simulate delay for async operation

                baseData = await (from m in _context.MowKitchens
                                  join mr in _context.MowRoutesKitchens on m.Id equals mr.MowKitchenId into mrj
                                  from mr in mrj.DefaultIfEmpty()
                                  join r in _context.MowRoutes on mr.MowRoutesId equals r.Id into rj
                                  from r in rj.DefaultIfEmpty()
                                  join oi in _context.Traylist_Order_Item_Custom_dates on r.RouteId equals oi.RouteId into oij
                                  from oi in oij.DefaultIfEmpty()
                                  join mt in _context.MowMealTypes on oi.MealTypeId equals mt.MealId into mtj
                                  from mt in mtj.DefaultIfEmpty()
                                  where m.KitId == listRequest.KitchenId
                                  && string.Compare(oi.OrderDate, fromDate) >= 0
                                  && string.Compare(oi.OrderDate, toDate) <= 0
                                  select new Query
                                  {
                                      RouteName = r.RouteName,
                                      MealCategory = oi.MealCategory,
                                      MealName = mt.MealName,
                                      OrderDate = oi.OrderDate,
                                      Quantity = oi.Quantity
                                  }).ToListAsync(ct);
            }
            else if(isMonth)
            {
                var month = listRequest.FromDate.Value.Month;
                if(month < DateTime.Now.Month)
                {
                    baseData = await (from m in _context.MowKitchens
                                      join mr in _context.MowRoutesKitchens on m.Id equals mr.MowKitchenId into mrj
                                      from mr in mrj.DefaultIfEmpty()
                                      join r in _context.MowRoutes on mr.MowRoutesId equals r.Id into rj
                                      from r in rj.DefaultIfEmpty()
                                      join oi in _context.SmartqOrderItems on r.RouteId equals oi.RouteId into oij
                                      from oi in oij.DefaultIfEmpty()
                                      join mt in _context.MowMealTypes on oi.MealTypeId equals mt.MealId into mtj
                                      from mt in mtj.DefaultIfEmpty()
                                      where m.KitId == listRequest.KitchenId
                                      && string.Compare(oi.OrderDate, fromDate) >= 0
                                      && string.Compare(oi.OrderDate, toDate) <= 0
                                      select new Query
                                      {
                                          RouteName = r.RouteName,
                                          MealCategory = oi.MealCategory,
                                          MealName = mt.MealName,
                                          OrderDate = oi.OrderDate,
                                          Quantity = oi.Quantity
                                      }).ToListAsync(ct);

                }
                else
                {
                    var toDates = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd");
                    baseData = await (from m in _context.MowKitchens
                                      join mr in _context.MowRoutesKitchens on m.Id equals mr.MowKitchenId into mrj
                                      from mr in mrj.DefaultIfEmpty()
                                      join r in _context.MowRoutes on mr.MowRoutesId equals r.Id into rj
                                      from r in rj.DefaultIfEmpty()
                                      join oi in _context.SmartqOrderItems on r.RouteId equals oi.RouteId into oij
                                      from oi in oij.DefaultIfEmpty()
                                      join mt in _context.MowMealTypes on oi.MealTypeId equals mt.MealId into mtj
                                      from mt in mtj.DefaultIfEmpty()
                                      where m.KitId == listRequest.KitchenId
                                      && string.Compare(oi.OrderDate, fromDate) >= 0
                                      && string.Compare(oi.OrderDate, toDates) <= 0
                                      select new Query
                                      {
                                          RouteName = r.RouteName,
                                          MealCategory = oi.MealCategory,
                                          MealName = mt.MealName,
                                          OrderDate = oi.OrderDate,
                                          Quantity = oi.Quantity
                                      }).ToListAsync(ct);

                }
            }
            else
            {
                if (DateTime.Now.TimeOfDay > cutOff.Value.TimeOfDay)
                {
                    baseData = await (from m in _context.MowKitchens
                                      join mr in _context.MowRoutesKitchens on m.Id equals mr.MowKitchenId into mrj
                                      from mr in mrj.DefaultIfEmpty()
                                      join r in _context.MowRoutes on mr.MowRoutesId equals r.Id into rj
                                      from r in rj.DefaultIfEmpty()
                                      join oi in _context.SmartqOrderItems on r.RouteId equals oi.RouteId into oij
                                      from oi in oij.DefaultIfEmpty()
                                      join mt in _context.MowMealTypes on oi.MealTypeId equals mt.MealId into mtj
                                      from mt in mtj.DefaultIfEmpty()
                                      where m.KitId == listRequest.KitchenId
                                      && string.Compare(oi.OrderDate, fromDate) >= 0
                                      && string.Compare(oi.OrderDate, toDate) <= 0
                                      select new Query
                                      {
                                          RouteName = r.RouteName,
                                          MealCategory = oi.MealCategory,
                                          MealName = mt.MealName,
                                          OrderDate = oi.OrderDate,
                                          Quantity = oi.Quantity
                                      }).ToListAsync(ct);
                }
                else
                {
                    var fromDateParam = new MySqlParameter("@fromDate", fromDate);
                    var toDateParam = new MySqlParameter("@toDate", toDate);
                    var kitIdParam = new MySqlParameter("@kitId", listRequest.KitchenId);

                    var result = await _context
                        .Database.ExecuteSqlRawAsync(MealName.TrayLisySpCall.GetDescription(), kitIdParam, fromDateParam, toDateParam);
                    Task.Delay(2000, ct).Wait(ct); // Simulate delay for async operation

                    baseData = await (from m in _context.MowKitchens
                                      join mr in _context.MowRoutesKitchens on m.Id equals mr.MowKitchenId into mrj
                                      from mr in mrj.DefaultIfEmpty()
                                      join r in _context.MowRoutes on mr.MowRoutesId equals r.Id into rj
                                      from r in rj.DefaultIfEmpty()
                                      join oi in _context.Traylist_Order_Item_Custom_dates on r.RouteId equals oi.RouteId into oij
                                      from oi in oij.DefaultIfEmpty()
                                      join mt in _context.MowMealTypes on oi.MealTypeId equals mt.MealId into mtj
                                      from mt in mtj.DefaultIfEmpty()
                                      where m.KitId == listRequest.KitchenId
                                      && string.Compare(oi.OrderDate, fromDate) >= 0
                                      && string.Compare(oi.OrderDate, toDate) <= 0
                                      select new Query
                                      {
                                          RouteName = r.RouteName,
                                          MealCategory = oi.MealCategory,
                                          MealName = mt.MealName,
                                          OrderDate = oi.OrderDate,
                                          Quantity = oi.Quantity
                                      }).ToListAsync(ct);
                }
               
                
            }
            return baseData;
        }
        public async Task<List<TrayListDto>> GetTrayListAsync(TrayListRequest listRequest, CancellationToken ct)
        {
            string fromDate = listRequest.FromDate?.ToString(DateConstants.DateFormat) ?? "";
            string toDate = listRequest.ToDate?.ToString(DateConstants.DateFormat) ?? "";

            bool isTomorrow = DateTime.TryParse(fromDate, CultureInfo.InvariantCulture, out DateTime parsedTomorrowDate) &&
                  parsedTomorrowDate.Date == DateTime.Today.AddDays(1);

            bool isFutureDate = DateTime.TryParse(fromDate, CultureInfo.InvariantCulture, out DateTime parsedFromDate) && parsedFromDate > DateTime.Today.AddDays(1);
            List<Query> baseData = null!;

            bool isMonth = (listRequest.Type == 3) ? true : false;

            List<TrayListDto> listTray = new List<TrayListDto>();
            baseData = await GetBase(isFutureDate, isTomorrow, isMonth, listRequest, fromDate, toDate, ct);
            // Step 2: Regular meal quantities
            var meals = baseData
                .GroupBy(x => new { x.RouteName, x.MealCategory, x.MealName, x.OrderDate })
                .Select(g => new
                {
                    g.Key.RouteName,
                    g.Key.MealCategory,
                    MealName = g.Key.MealName,
                    g.Key.OrderDate,
                    MealQuantity = g.Sum(x => x.Quantity)
                });

            // Step 3: Route-category TOTAL
            var totalsPerRoute = baseData
                .GroupBy(x => new { x.RouteName, x.MealCategory, x.OrderDate })
                .Select(g => new
                {
                    g.Key.RouteName,
                    g.Key.MealCategory,
                    MealName = Column.TotalCaps.GetDescription(),
                    g.Key.OrderDate,
                    MealQuantity = g.Sum(x => x.Quantity)
                });

            // Step 4: Combine cte2
            var cte2 = meals.Concat(totalsPerRoute).ToList();

            // Step 5: Add 'Z_ZGrand_Total' TOTAL_new per category
            var grandTotalsPerCategory = cte2
                .Where(x => x.MealName == Column.TotalCaps.GetDescription())
                .GroupBy(x => new { x.MealCategory, x.OrderDate })
                .Select(g => new
                {
                    RouteName = Column.Total.GetDescription() + " ",
                    g.Key.MealCategory,
                    MealName = Column.TotalNew.GetDescription(),
                    g.Key.OrderDate,
                    MealQuantity = g.Sum(x => x.MealQuantity)
                });

            var grandTotalsDetailed = cte2
                .Where(x => x.MealName != Column.TotalCaps.GetDescription())
                .GroupBy(x => new { x.MealCategory, x.MealName, x.OrderDate })
                .Select(g => new
                {
                    RouteName = Column.Total.GetDescription() + " ",
                    g.Key.MealCategory,
                    MealName = g.Key.MealName ?? " ",
                    g.Key.OrderDate,
                    MealQuantity = g.Sum(x => x.MealQuantity)
                });

            var finalResults = cte2
       .Concat(grandTotalsPerCategory)
       .Concat(grandTotalsDetailed)
       .Select(x => new
       {
           SortGroup = x.RouteName == Column.Total.GetDescription() + " " ? 2 : 1, // 1 = Normal, 2 = Grand Total
           SortMealName = x.MealName == Column.TotalCaps.GetDescription() ? 0 : 1,     // Puts TOTAL rows above meal names in each group
           x.RouteName,
           x.MealCategory,
           MealName = x.MealName == Column.TotalNew.GetDescription() ? Column.TotalCaps.GetDescription() : x.MealName ?? " ",
           x.OrderDate,
           x.MealQuantity
       })
       .OrderBy(x => x.SortGroup)
       .ThenBy(x => x.RouteName)
       .ThenBy(x => x.OrderDate)
       .ThenBy(x => x.MealCategory)
       .ThenBy(x => x.SortMealName)
       .ThenBy(x => x.MealName)
       .ToList();

            var routeGroup = finalResults.GroupBy(x => x.RouteName).Select(x => x).ToList();
            foreach (var k in routeGroup)
            {
                TrayListDto trayList = new TrayListDto();
                trayList.RouteName = k.FirstOrDefault()?.RouteName ?? "";
                var m = k.Where(x => x.MealCategory == Column.Main.GetDescription() && (x.MealName == Column.TotalCaps.GetDescription() || x.MealName == $" {Column.TotalNew.GetDescription()}")).Sum(x => x.MealQuantity ?? 0);
                trayList.TotalMains = Convert.ToInt32(m);
                trayList.Mains = k.Where(x => x.MealCategory == Column.Main.GetDescription() && x.MealName != Column.TotalCaps.GetDescription()).GroupBy(x => x.MealName)
                .Select(g => new MealTypeDetails
                {
                    MealName = g.Key,
                    Quantity = g.Sum(x => x.MealQuantity)
                })
                .ToList();

                /********* DS *********/
                var ds = k.Where(x => x.MealCategory == Column.Dessert.GetDescription() && (x.MealName == Column.TotalCaps.GetDescription() || x.MealName == $" {Column.TotalNew.GetDescription()}")).Sum(x => x.MealQuantity ?? 0);
                trayList.TotalDesserts = Convert.ToInt32(ds);
                trayList.Desserts = k.Where(x => x.MealCategory == Column.Dessert.GetDescription() && x.MealName != Column.TotalCaps.GetDescription()).GroupBy(x => x.MealName)
                .Select(g => new MealTypeDetails
                {
                    MealName = g.Key,
                    Quantity = g.Sum(x => x.MealQuantity)
                })
                .ToList();

                /********* FM *********/
                var fm = k
                .Where(x => x.MealCategory == Column.FrozenMain.GetDescription() && (x.MealName == Column.TotalCaps.GetDescription() || x.MealName == Column.TotalNew.GetDescription())).Sum(x => x.MealQuantity ?? 0);
                trayList.TotalFrozenMains = Convert.ToInt32(fm);
                if (fm > 0)
                {
                    trayList.FrozenMains = k.Where(x => x.MealCategory == Column.FrozenMain.GetDescription() && x.MealName != Column.TotalCaps.GetDescription()).GroupBy(x => x.MealName)
                    .Select(g => new MealTypeDetails
                    {
                        MealName = g.Key,
                        Quantity = g.Sum(x => x.MealQuantity)
                    })
                    .ToList();
                }

                /********* FDS *********/
                var fds = k.Where(x => x.MealCategory == Column.FrozenDessert.GetDescription() && (x.MealName == Column.TotalCaps.GetDescription() || x.MealName == $" {Column.TotalNew.GetDescription()}")).Sum(x => x.MealQuantity ?? 0);
                trayList.TotalFrozenDesserts = Convert.ToInt32(fds);
                trayList.FrozenDesserts = k.Where(x => x.MealCategory == Column.FrozenDessert.GetDescription() && x.MealName != Column.TotalCaps.GetDescription()).GroupBy(x => x.MealName)
                .Select(g => new MealTypeDetails
                {
                    MealName = g.Key,
                    Quantity = g.Sum(x => x.MealQuantity)
                })
                .ToList();
                listTray.Add(trayList);
            }

            if (listTray?.Any() == true)
            {
                var tray = listTray?.FirstOrDefault();
                var template = await _context.MowEmailTemplates
                    .Where(x => x.TemplateName == "TrayList")
                    .Select(x => x.EmailTemplate)
                    .FirstOrDefaultAsync();

                if (tray != null && template != null)
                {
                    tray.HtmlPdfTemplate = template;
                }
            }
            return listTray;
        }




        public async Task<List<DriverOrderDto>> GetDriverListAsync(CustomListRequest listRequest, CancellationToken ct)
        {
            string fromDate = listRequest.FromDate?.ToString("yyyy-MM-dd") ?? "";
            string toDate = listRequest.ToDate?.ToString("yyyy-MM-dd") ?? "";

            var fromDateParam = new MySqlParameter("@fromDate", fromDate);
            var toDateParam = new MySqlParameter("@toDate", toDate);
            var kitIdParam = new MySqlParameter("@kitId", listRequest.KitchenId);

          
            var result = await _context.Set<DriverOrderDto>()
                .FromSqlRaw(MealName.DriverSpCall.GetDescription(), kitIdParam, fromDateParam, toDateParam)
                .ToListAsync();

            return result;
        }
        public Task<List<RouteSummaryDto>> GetRouteMealAsync(List<DriverOrderDto> driverOrders, CancellationToken ct)
        {
            var dataCte = driverOrders
                .SelectMany(d =>
                {
                    var mealEntries = new List<(string MealCategory, long Quantity)>();
                    if (!string.IsNullOrEmpty(d.MealQty))
                    {
                        var mealItems = d.MealQty.Split(',', StringSplitOptions.RemoveEmptyEntries);
                        foreach (var item in mealItems)
                        {
                            var parts = item.Trim().Split(' ');
                            if (parts.Length >= 3)
                            {
                                string category = parts[0];
                                long qty = long.TryParse(parts[1], out var q) ? q : 0;
                                string mealType = parts[2];
                                string mealName = category switch
                                {
                                    var mn when mn == MealCategoryName.MN.GetDescription() => mealType switch
                                    {
                                        "STD" => MealName.StandardMeal.GetDescription(),
                                        "SM" => MealName.SpecialMeal.GetDescription(),
                                        "FMN" => MealName.FrozenSpecialMeal.GetDescription(),
                                        _ => null
                                    },
                                    var ds when ds == MealCategoryName.DS.GetDescription() => mealType switch
                                    {
                                        "SDS" => MealName.StandardDessert.GetDescription(),
                                        "SD" => MealName.SpecialDessert.GetDescription(),
                                        "FDS" => MealName.FrozenSpecialDessert.GetDescription(),
                                        _ => null
                                    },
                                    var fmn when fmn == MealCategoryName.FMN.GetDescription() => MealName.FrozenSpecialMeal.GetDescription(),
                                    var fds when fds == MealCategoryName.FDS.GetDescription() => MealName.FrozenSpecialDessert.GetDescription(),
                                    _ => null
                                };

                                if (!string.IsNullOrEmpty(mealName))
                                {
                                    mealEntries.Add((mealName, qty));
                                }
                            }
                        }
                    }
                    return mealEntries.Select(me => new
                    {
                        d.RouteName,
                        d.OrderDate,
                        MealName = me.MealCategory,
                        Quantity = me.Quantity,
                        UserId = d.ClientId
                    });
                })
                .ToList();

            var categorySummary = dataCte
                .GroupBy(x => new { x.RouteName, x.OrderDate, x.MealName })
                .Select(g => new
                {
                    g.Key.RouteName,
                    g.Key.OrderDate,
                    g.Key.MealName,
                    Qty = g.Sum(x => x.Quantity)
                })
                .ToList();

            var clientCountSummary = dataCte
                .GroupBy(x => new { x.RouteName, x.OrderDate })
                .Select(g => new
                {
                    g.Key.RouteName,
                    g.Key.OrderDate,
                    ClientCount = g.Select(x => x.UserId).Distinct().Count()
                })
                .ToList();

            var finalOutput = categorySummary
                .GroupBy(cs => new { cs.RouteName, cs.OrderDate })
                .Select(group =>
                {
                    var cc = clientCountSummary.FirstOrDefault(c => c.RouteName == group.Key.RouteName && c.OrderDate == group.Key.OrderDate);

                    long STD = group.Where(cs => cs.MealName == MealName.StandardMeal.GetDescription()).Sum(cs => (long)cs.Qty);
                    long SM = group.Where(cs => cs.MealName == MealName.SpecialMeal.GetDescription()).Sum(cs => (long)cs.Qty);
                    long SDS = group.Where(cs => cs.MealName == MealName.StandardDessert.GetDescription()).Sum(cs => (long)cs.Qty);
                    long SD = group.Where(cs => cs.MealName == MealName.SpecialDessert.GetDescription()).Sum(cs => (long)cs.Qty);
                    long FSD = group.Where(cs => cs.MealName == MealName.FrozenSpecialDessert.GetDescription()).Sum(cs => (long)cs.Qty);
                    long FSM = group.Where(cs => cs.MealName == MealName.FrozenSpecialMeal.GetDescription()).Sum(cs => (long)cs.Qty);

                    return new RouteSummaryDto
                    {
                        RouteName = group.Key.RouteName,
                        OrderDate = group.Key.OrderDate, 
                        STD = STD,
                        SM = SM,
                        SDS = SDS,
                        SD = SD,
                        FSD = FSD,
                        FSM = FSM,
                        MN = STD + SM,
                        DS = SDS + SD,
                        FDS = FSD,
                        FMN = FSM,
                        ClientCount = cc?.ClientCount ?? 0
                    };
                })
                .OrderBy(x => x.RouteName)
                .ThenBy(x => x.OrderDate)
                .ToList();

            return Task.FromResult(finalOutput);
        }


        public async Task<List<LabelListDto>> GetLabelListAsync(CustomListRequest listRequest, CancellationToken ct, RequestIdDto id)
        {
          
                string fromDate = listRequest.FromDate?.ToString("yyyy-MM-dd") ?? "";
                string toDate = listRequest.ToDate?.ToString("yyyy-MM-dd") ?? "";

                var fromDateParam = new MySqlParameter("@fromDate", fromDate);
                var toDateParam = new MySqlParameter("@toDate", toDate);
                var kitIdParam = new MySqlParameter("@kitId", listRequest.KitchenId);


                var result = await _context.Set<LabelListDto>()
                    .FromSqlRaw(MealName.LabelSpCall.GetDescription(), kitIdParam, fromDateParam, toDateParam)
                    .ToListAsync();

                return result;
           
        }

        public class Query
        {
            public string? RouteName { get; set; }
            public string? MealCategory { get; set; }
            public string? MealName { get; set; }
            public string? OrderDate { get; set; }
            public int? Quantity { get; set; }
        }

    }
}


