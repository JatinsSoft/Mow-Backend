using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using Microsoft.EntityFrameworkCore;
using static MealsOnWheels.Data.RequestEnum.RequestEnum;
namespace MealsOnWheels.Data.Repository.master
{
    public class KitchenDetailsRepository : MowRepository<MowKitchen>, IKitchenDetailsRepository
    {
        private readonly MowContext _context;
        public KitchenDetailsRepository(MowContext dbContext) : base(dbContext) => _context = dbContext;
        public async Task<MowKitchen?> GetKitchenWiseDetailList(long kitchenId, CancellationToken ct)
        {
            var kitchenDetail = await (from k in _context.MowKitchens
                                       where k.Id == kitchenId
                                       select new MowKitchen
                                       {
                                           Id = k.Id,
                                           KitName = k.KitName,
                                           EmailId = k.EmailId,
                                           PrimaryCno = k.PrimaryCno,
                                           KitAddress = k.KitAddress,
                                           Zipcode = k.Zipcode,
                                           CutoffTime = k.CutoffTime,
                                           ForecastCutoffTime = k.ForecastCutoffTime,
                                           CostCenter = k.CostCenter,
                                           DriversNote = k.DriversNote,
                                           CreatedDate = k.CreatedDate,
                                           ChangedDate = k.ChangedDate,
                                           SystemChangedBy = k.SystemChangedBy,
                                           SystemOwner = k.SystemOwner,
                                           KitId = k.KitId,
                                           City2 = k.City2,
                                           Status = k.Status,
                                           CityName = (from kc in _context.MowKitchenCities
                                                       join c in _context.MowCities on kc.MowCityId equals c.Id
                                                       where kc.MowKitchenId == k.Id
                                                       select c.Name).FirstOrDefault(),
                                           DhbNames = (from dk in _context.MowDhbKitchens
                                                       join d in _context.MowDhbs on dk.MowDhbId equals d.Id
                                                       where dk.MowKitchenId == k.Id
                                                       select d.DhbName ?? string.Empty).ToList()
                                       }).FirstOrDefaultAsync(ct);

            if (kitchenDetail == null) return null;

            // Get Route and Driver associations
            var routeDriverData = await (from rk in _context.MowRoutesKitchens
                                         join r in _context.MowRoutes on rk.MowRoutesId equals r.Id
                                         join rd in _context.MowRoutesDriverAssociations on r.Id equals rd.MowRoutesId into rdGroup
                                         from rd in rdGroup.DefaultIfEmpty()
                                         join da in _context.MowDriverAssociations on rd.MowDriverAssociationId equals da.Id into daGroup
                                         from da in daGroup.DefaultIfEmpty()
                                         where rk.MowKitchenId == kitchenId
                                         select new { r.RouteName, DriverName = da.Name }).ToListAsync(ct);

            kitchenDetail.RouteNames = routeDriverData.Select(r => r.RouteName).Where(n => !string.IsNullOrEmpty(n)).Distinct().ToList();
            kitchenDetail.DriverAssociationNames = routeDriverData.Select(r => r.DriverName).Where(n => !string.IsNullOrEmpty(n)).Distinct().ToList();

            return kitchenDetail;
        }
        public async Task<int> SaveNewKitchen(MowKitchen kitchen, CancellationToken ct)
        {
            var existingKitchen = await _context.MowKitchens
             .AnyAsync(k => k.Id != kitchen.Id && k.KitName!.ToLower() == kitchen.KitName!.ToLower(), ct);
            if (existingKitchen)
            {
                return -1;
            }
            await Add(kitchen, ct);
            var result = await UpdateCityAndDhbData(kitchen, ct);
            return result;
        }
        public async Task<int> UpdateKitchenDetailsList(MowKitchen entity, CancellationToken ct)
        {
            var existingKitchen = await _context.MowKitchens
                .AnyAsync(k => k.Id != entity.Id && k.KitName!.ToLower() == entity.KitName!.ToLower(), ct);
            if (existingKitchen)
            {
                return -1;
            }
            var template = await GetFirstOrDefault(m => m.Id == entity.Id, ct);
            _context.Entry(template).OriginalValues.SetValues(template);
            _context.Entry(template).CurrentValues.SetValues(entity);
            return await Update(entity, ct);
        }
        public async Task<List<MowKitchen>> GetCityAndDhbData(List<MowKitchen> kitchens)
        {
            foreach (var kitchen in kitchens)
            {
                kitchen.CityName = await _context.MowKitchenCities
                                  .Where(kc => kc.MowKitchenId == kitchen.Id)
                                  .Join(_context.MowCities,
                                  kc => kc.MowCityId,
                                  c => c.Id,
                                  (kc, c) => c.Name)
                                  .FirstOrDefaultAsync() ?? string.Empty;
                kitchen.DhbNames = await _context.MowDhbKitchens
                            .Where(dk => dk.MowKitchenId == kitchen.Id)
                            .Join(_context.MowDhbs,
                                  dk => dk.MowDhbId,
                                  d => d.Id,
                                  (dk, d) => d.DhbName ?? string.Empty).ToListAsync();
            }
            return kitchens;
        }
        public async Task<int> UpdateCityAndDhbData(MowKitchen kitchen, CancellationToken ct)
        {
            var cityResult = await UpdateCityRelation(kitchen, ct);
            var dhbResult = await UpdateDhbRelations(kitchen, ct);
            return cityResult + dhbResult;
        }
        private async Task<int> UpdateCityRelation(MowKitchen entity, CancellationToken ct)
        {
            var existingRelations = await _context.MowKitchenCities.Where(kc => kc.MowKitchenId == entity.Id).ToListAsync(ct);
            var city = await _context.MowCities.FirstOrDefaultAsync(c => c.Name == entity.CityName, ct);
            if (city != null)
            {
                var cityId = city.Id;
                var existingRelation = existingRelations.FirstOrDefault(r => r.MowCityId == cityId);
                var relationsToRemove = existingRelations.Where(r => r.MowCityId != cityId).ToList();
                if (relationsToRemove.Count > 0)
                {
                    _context.MowKitchenCities.RemoveRange(relationsToRemove);
                }
                if (existingRelation == null)
                {
                    await _context.MowKitchenCities.AddAsync(new MowKitchenCity { MowKitchenId = entity.Id, MowCityId = cityId }, ct);
                }
                return await _context.SaveChangesAsync(ct);
            }
            return 0;
        }
        private async Task<int> UpdateDhbRelations(MowKitchen entity, CancellationToken ct)
        {
            var existingRelations = await _context.MowDhbKitchens.Where(dk => dk.MowKitchenId == entity.Id).ToListAsync(ct);
            var dhbIds = await _context.MowDhbs.Where(d =>
            entity.DhbNames!.Contains(d.DhbName!)).Select(d => d.Id).ToListAsync(ct);
            var relationsToRemove = existingRelations.Where(er => !dhbIds.Contains(er.MowDhbId)).ToList();
            if (relationsToRemove.Count > 0)
            {
                _context.MowDhbKitchens.RemoveRange(relationsToRemove);
            }
            var existingDhbIds = existingRelations.Select(er => er.MowDhbId).ToHashSet();
            var newRelations = dhbIds.Where(dhbId => !existingDhbIds.Contains(dhbId))
                .Select(dhbId => new MowDhbKitchen
                {
                    MowKitchenId = entity.Id,
                    MowDhbId = dhbId
                }).ToList();
            if (newRelations.Count > 0)
            {
                await _context.MowDhbKitchens.AddRangeAsync(newRelations, ct);
            }
            return await _context.SaveChangesAsync(ct);
        }
        public async Task<(IList<MowKitchen>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search, searchDto, isActive);
            query = query.OrderBy(v => v.KitName);
            var totalRecords = await query.CountAsync(ct);
            var paginationInformation = new PaginationInformation(totalRecords, paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }
        private IQueryable<MowKitchen> BuildTemplateSearchQuery(string? search, string? searchDto, bool isActive)
        {
            var query = from app in _context.MowKitchens
                        orderby app.KitName ascending
                        select new MowKitchen
                        {
                            Id = app.Id,
                            KitName = app.KitName,
                            EmailId = app.EmailId,
                            PrimaryCno = app.PrimaryCno,
                            KitAddress = app.KitAddress,
                            Zipcode = app.Zipcode,
                            CutoffTime = app.CutoffTime,
                            ForecastCutoffTime = app.ForecastCutoffTime,
                            CostCenter = app.CostCenter,
                            DriversNote = app.DriversNote,
                            CreatedDate = app.CreatedDate,
                            ChangedDate = app.ChangedDate,
                            SystemChangedBy = app.SystemChangedBy,
                            SystemOwner = app.SystemOwner,
                            KitId = app.KitId,
                            City2 = app.City2,
                            Status = app.Status
                        };
            if (!string.IsNullOrEmpty(search))
            {
                var trimmedSearch = search.Trim().ToLower();

                query = query.Where(u =>
                    (!string.IsNullOrEmpty(u.KitName) && u.KitName.ToLower().Contains(trimmedSearch)) ||
                    (!string.IsNullOrEmpty(u.EmailId) && u.EmailId.ToLower().Contains(trimmedSearch))
                );
            }
            if (!string.IsNullOrEmpty(searchDto))
            {
                var trimmedSearchDto = searchDto.Trim();
                query = query.Where(k =>
                    _context.MowDhbKitchens
                        .Join(_context.MowDhbs,
                              dk => dk.MowDhbId,
                              d => d.Id,
                              (dk, d) => new { dk.MowKitchenId, d.DhbName })
                        .Where(x => (x.DhbName ?? string.Empty).Contains(trimmedSearchDto))
                        .Select(x => x.MowKitchenId)
                        .Contains(k.Id)
                );
            }
            if (isActive)
            {
                query = query.Where(u => u.Status!.Equals(StatusType.ActiveStatus.GetDescription()));
            }
            query = query.Where(u =>!string.IsNullOrWhiteSpace(u.KitName) && !u.KitName.Equals("All", StringComparison.OrdinalIgnoreCase));
            return query;
        }
        public async Task<bool> DeactivateKitchen(long id, CancellationToken ct)
        {
            var kitchen = await _context.MowKitchens.FindAsync([id], ct);
            if (kitchen != null)
            {
                kitchen.Status = StatusType.InActiveStatus.GetDescription();
                _context.Update(kitchen);
                await _context.SaveChangesAsync(ct);
                return true;
            }
            return false;
        }
    }
}
