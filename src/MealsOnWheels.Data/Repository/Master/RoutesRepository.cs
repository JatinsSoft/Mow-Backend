using Microsoft.EntityFrameworkCore;
using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Data.MowModels;

using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Data.Repository.Master
{

    public class RoutesRepository : MowRepository<MowRoute>, IRoutesRepository
    {
        private readonly MowContext context;
        public RoutesRepository(MowContext dbContext) : base(dbContext) => context = dbContext;

        public async Task<long> CreateOrUpdateRoute(RoutesDto data, CancellationToken ct)
        {
            try
            {
                if (await IsDuplicatedRouteName(data.RouteName, data.Id, ct))
                {
                    return -1;
                }

                var model = await GetOrCreateRouteEntity(data.Id, ct);
                UpdateRouteProperties(model, data);

                if (model.Id == 0)
                {
                    model.CreatedDate = DateTime.Now;
                    model.Status = StatusType.ActiveStatus.GetDescription();
                    await Add(model, ct);
                    await context.SaveChangesAsync(ct); 
                }
                else
                {
                    context.MowRoutes.Update(model);
                    await context.SaveChangesAsync(ct); 
                }

                await UpdateDriverAssociation(model.Id, data.DriverAssciationId, ct);
                await UpdateKitchenAssociation(model.Id, data.KitchenId, ct);

                await context.SaveChangesAsync(ct);

                return model.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        private async Task<bool> IsDuplicatedRouteName(string? routeName, long id, CancellationToken ct)
        {
            return await context.MowRoutes
                .AnyAsync(d => d.RouteName == routeName && d.Id != id, ct);
        }

        private async Task<MowRoute> GetOrCreateRouteEntity(long id, CancellationToken ct)
        {
            return await context.MowRoutes.FirstOrDefaultAsync(d => d.Id == id, ct) ?? new MowRoute();
        }

        private static void UpdateRouteProperties(MowRoute model, RoutesDto data)
        {
            model.RouteName = data.RouteName;
            model.SystemOwner = data.SystemOwner;
            model.Status = data.Status;
            model.SystemChangedBy = data.SystemOwner;
            model.ChangedDate = DateTime.Now;
        }

        private async Task UpdateDriverAssociation(long routeId, long driverAssociationId, CancellationToken ct)
        {
            var existing = await context.MowRoutesDriverAssociations
                .Where(d => d.MowRoutesId == routeId)
                .ToListAsync(ct);

            if (existing.Any())
            {
                context.MowRoutesDriverAssociations.RemoveRange(existing);
            }

            if (driverAssociationId > 0)
            {
                var driverExists = await context.MowDriverAssociations
                    .AnyAsync(d => d.Id == driverAssociationId, ct);

                if (!driverExists)
                    throw new InvalidOperationException($"Driver Association ID {driverAssociationId} not found.");

                var driverData = new MowRoutesDriverAssociation
                {
                    MowRoutesId = routeId,
                    MowDriverAssociationId = driverAssociationId
                };
                await context.MowRoutesDriverAssociations.AddAsync(driverData, ct);
            }
        }

        private async Task UpdateKitchenAssociation(long routeId, long kitchenId, CancellationToken ct)
        {
            var existing = await context.MowRoutesKitchens
                .Where(d => d.MowRoutesId == routeId)
                .ToListAsync(ct);

            if (existing.Any())
            {
                context.MowRoutesKitchens.RemoveRange(existing);
            }

            if (kitchenId > 0)
            {
                var kitchenExists = await context.MowKitchens
                    .AnyAsync(k => k.Id == kitchenId, ct);

                if (!kitchenExists)
                    throw new InvalidOperationException($"Kitchen ID {kitchenId} not found.");

                var kitchenData = new MowRoutesKitchen
                {
                    MowRoutesId = routeId,
                    MowKitchenId = kitchenId
                };
                await context.MowRoutesKitchens.AddAsync(kitchenData, ct);
            }
        }


        public async Task<(IList<RoutesResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search, searchDto, isActive);
            query = query.OrderBy(v => v.RouteName);
            var paginationInformation = new PaginationInformation(query.Count(), paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }

        private IQueryable<RoutesResponseDto> BuildTemplateSearchQuery(string? search, string? searchDto, bool isActive)
        {
            var query = from app in context.MowRoutes
                        join routeDriver in context.MowRoutesDriverAssociations on app.Id equals routeDriver.MowRoutesId
                        join driver in context.MowDriverAssociations on routeDriver.MowDriverAssociationId equals driver.Id
                        join routeKitchen in context.MowRoutesKitchens on app.Id equals routeKitchen.MowRoutesId
                        join kitchen in context.MowKitchens on routeKitchen.MowKitchenId equals kitchen.Id
                        orderby app.RouteName ascending
                        select new RoutesResponseDto
                        {
                            Id = app.Id,
                            RouteName = app.RouteName,
                            Status = app.Status,
                            CreatedDate = app.CreatedDate,
                            SystemOwner = app.SystemOwner,
                            DriverAssciationId = driver.Id,
                            kitchenId = kitchen.Id,
                            DriverAsscoationName = driver.Name,
                            KitchenName = kitchen.KitName,
                        };
            if (!string.IsNullOrEmpty(searchDto))

            {

                var trimmedSearchDto = searchDto.Trim().ToLower();

                query = query.Where(k =>

                context.MowRoutesKitchens

                        .Join(context.MowKitchens,

                              dk => dk.MowKitchenId,

                              d => d.Id,

                              (dk, d) => new { dk.MowRoutesId, d.KitName })

                        .Where(x => (x.KitName!.Trim().ToLower() ?? string.Empty).Contains(trimmedSearchDto))

                        .Select(x => x.MowRoutesId)

                        .Contains(k.Id)

                );

            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.RouteName!.Contains(search.Trim()));
            }
          
            if (isActive)
            {
                query = query.Where(u => u.Status == StatusType.ActiveStatus.GetDescription());
            }

            return query;
        }

        public async Task<RoutesResponseDto> GetById(RequestIdDto data, CancellationToken ct)
        {
            var applicationModel = await context.MowRoutes
               .Where(app => app.Id == data.Id)
               .Select(app => new RoutesResponseDto
               {
                   Id = app.Id,
                   RouteId=app.RouteId,
                   Status = app.Status,
                   CreatedDate = app.CreatedDate,
                   RouteName = app.RouteName,
                   SystemOwner = app.SystemOwner,
                   DriverAsscoationName = context.MowRoutesDriverAssociations
                       .Where(dc => dc.MowRoutesId == app.Id)
                       .Join(context.MowDriverAssociations, dc => dc.MowDriverAssociationId, c => c.Id, (dc, c) => c.Name)
                       .FirstOrDefault() ?? string.Empty, // Handle null value
                   DriverAssciationId = context.MowRoutesDriverAssociations
                       .Where(dc => dc.MowRoutesId == app.Id)
                       .Select(dc => dc.MowDriverAssociationId)
                       .FirstOrDefault(),
                   KitchenName = context.MowRoutesKitchens
                       .Where(dc => dc.MowRoutesId == app.Id)
                       .Join(context.MowKitchens, dc => dc.MowKitchenId, c => c.Id, (dc, c) => c.KitName)
                       .FirstOrDefault() ?? string.Empty, // Handle null value
                   kitchenId = context.MowRoutesKitchens
                       .Where(dc => dc.MowRoutesId == app.Id)
                       .Select(dc => dc.MowKitchenId)
                       .FirstOrDefault()

               })
              .FirstOrDefaultAsync(ct);


            return applicationModel ?? new RoutesResponseDto();
        }



        public async Task<bool> DeactivateRoute(long id, CancellationToken ct)
        {
            var referrer = await context.MowRoutes.FindAsync(new object[] { id }, ct);
            if (referrer != null)
            {
                referrer.Status = "Inactive";
                context.Update(referrer);
                await context.SaveChangesAsync(ct);
                return true;
            }
            else
            {
                return false;
            }
        }
    

    }
}
