using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.EntityFrameworkCore;

namespace MealsOnWheels.Data.Repository.ClientSequence
{
    public class ClientSequenceRepository : MowRepository<MowClient>, IClientSequenceRepository
    {
        private readonly MowContext context;

        public ClientSequenceRepository(MowContext dbContext) : base(dbContext) => context = dbContext;

        public async Task<long> UpdateClientSequence(ClientSequenceRequestDto data, CancellationToken ct)
        {
            try
            {
              var model = await context.MowClients.FirstOrDefaultAsync(d => d.Id == data.Id, ct);
                if (model == null)
                {
                    return 0;
                }

                model.FirstName = data.FirstName;
                model.Address1 = data.Address1;
                model.SystemOwner = data.SystemOwner;
                model.Suburb = data.Suburb;
                model.SequenceNo = data.SequenceNo;
                model.ChangedDate = DateTime.Now;

                await Update(model, ct);

                var existingEditClientKitchen = await context.MowClientKitchens.FirstOrDefaultAsync(dc => dc.MowClientId == model.Id, ct);
                if (existingEditClientKitchen != null)
                {
                    existingEditClientKitchen.MowKitchenId = data.KitchenId;
                    context.MowClientKitchens.Update(existingEditClientKitchen);
                }
                else
                {
                    if (data.KitchenId > 0)
                    {
                        MowClientKitchen kitchenData = new MowClientKitchen()
                        {
                            MowClientId = model.Id,
                            MowKitchenId = data.KitchenId
                        };
                        await context.MowClientKitchens.AddAsync(kitchenData, ct);
                    }
                }

                var existingRoutekitchen = await context.MowClientRoutes.FirstOrDefaultAsync(dc => dc.MowClientId == model.Id, ct);
                if (existingRoutekitchen != null)
                {
                    existingRoutekitchen.MowRoutesId = data.RoutesId;
                    context.MowClientRoutes.Update(existingRoutekitchen);
                }
                else
                {
                    if (data.RoutesId > 0)
                    {
                        MowClientRoute routeData = new MowClientRoute()
                        {
                            MowClientId = model.Id,
                            MowRoutesId = data.RoutesId
                        };
                        await context.MowClientRoutes.AddAsync(routeData, ct);
                      
                    }
                }

                await context.SaveChangesAsync(ct);
                Console.WriteLine($"Changes saved for client ID: {model.Id}");
                return model.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
            return 0;
        }

        public async Task<(IList<ClientSequenceResponseDto>, PaginationInformation pageInfo)> GetFilteredData(
        PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search, searchDto, isActive);

    
            query = query.OrderBy(v => v.SequenceNo ?? int.MaxValue).ThenBy(v => v.FirstName);

       
            var paginationInformation = new PaginationInformation(query.Count(), paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);

            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }


        public async Task<List<MowRoute>> GetRoutesByKitchenId(long kitchenId, CancellationToken ct)
        {
            var routes = await (from rk in context.MowRoutesKitchens
                                join r in context.MowRoutes on rk.MowRoutesId equals r.Id
                                where rk.MowKitchenId == kitchenId
                                      && r.Status == "Active"
                                select new MowRoute
                                {
                                    Id = r.Id,
                                    RouteName = r.RouteName
                                }).ToListAsync(ct);

            return routes;
        }

        public async Task<List<MowClient>> GetClientsByRouteId(long routeId, CancellationToken ct)
{
    var clients = await (from client in context.MowClients
                         join clientRoute in context.MowClientRoutes on client.Id equals clientRoute.MowClientId
                         where clientRoute.MowRoutesId == routeId
                         select client).ToListAsync(ct);

    return clients;
}



        private IQueryable<ClientSequenceResponseDto> BuildTemplateSearchQuery(string? search, string? searchDto, bool isActive, long? kitchenId = null)
        {
            var query = from app in context.MowClients
                        join routeEditClient in context.MowClientRoutes on app.Id equals routeEditClient.MowClientId into routeEditClients
                        from routeEditClient in routeEditClients.DefaultIfEmpty()
                        join route in context.MowRoutes on routeEditClient.MowRoutesId equals route.RouteId into routes
                        from route in routes.DefaultIfEmpty()
                        join editClientkitchen in context.MowClientKitchens on app.Id equals editClientkitchen.MowClientId into editClientkitchens
                        from editClientkitchen in editClientkitchens.DefaultIfEmpty()
                        join ecSK in context.MowKitchens on editClientkitchen.MowKitchenId equals ecSK.KitId into ecSKs
                        from ecSK in ecSKs.DefaultIfEmpty()
                        orderby app.SequenceNo ascending, app.FirstName ascending 
                        select new ClientSequenceResponseDto
                        {
                            Id = app.Id,
                            UserId=app.UserId,
                            FirstName = app.FirstName,
                            Address1 = app.Address1,
                            Suburb = app.Suburb,
                            SequenceNo = app.SequenceNo,
                            KitchenId = ecSK != null ? ecSK.Id : 0,
                            RoutesId = route != null ? route.Id : 0,
                            Route = route != null ? route.RouteName : string.Empty,
                            Kitchen = ecSK != null ? ecSK.KitName : string.Empty,
                            SystemChangedBy = app.SystemChangedBy,
                            SystemOwner = app.SystemOwner,
                        };

         
            if (kitchenId.HasValue && kitchenId > 0)
            {
                query = query.Where(u => u.KitchenId == kitchenId.Value);
            }

           
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.FirstName!.Contains(search.Trim()));
            }
            if (!string.IsNullOrEmpty(searchDto))
            {
                query = query.Where(u => u.FirstName!.Contains(searchDto.Trim()));
            }

            return query;
        }

        public async Task<ClientSequenceResponseDto> GetById(RequestIdDto data, CancellationToken ct)
        {
            var applicationModel = await context.MowClients
               .Where(app => app.Id == data.Id)
               .Select(app => new ClientSequenceResponseDto
               {
                   Id = app.Id,
                   UserId=app.UserId,
                   FirstName = app.FirstName,
                   Address1 = app.Address1,
                   Suburb = app.Suburb,
                   SequenceNo = app.SequenceNo,
                   SystemChangedBy = app.SystemChangedBy,
                   SystemOwner = app.SystemOwner,
                   Route = context.MowClientRoutes
                       .Where(dc => dc.MowClientId == app.Id)
                       .Join(context.MowRoutes, dc => dc.MowRoutesId, c => c.Id, (dc, c) => c.RouteName)
                       .FirstOrDefault() ?? string.Empty,
                   RoutesId = context.MowClientRoutes
                       .Where(dc => dc.MowClientId == app.Id)
                       .Select(dc => dc.MowRoutesId)
                       .FirstOrDefault(),
                   Kitchen = context.MowClientKitchens
                       .Where(dc => dc.MowClientId == app.Id)
                       .Join(context.MowKitchens, dc => dc.MowKitchenId, c => c.Id, (dc, c) => c.KitName)
                       .FirstOrDefault() ?? string.Empty,
                   KitchenId = context.MowClientKitchens
                       .Where(dc => dc.MowClientId == app.Id)
                       .Select(dc => dc.MowKitchenId)
                       .FirstOrDefault()
               })
               .FirstOrDefaultAsync(ct);

            return applicationModel ?? new ClientSequenceResponseDto();
        }
    }
}

