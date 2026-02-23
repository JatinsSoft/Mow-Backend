using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.PageSetting.MealPrice;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.PageSetting.MealPrice;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.EntityFrameworkCore;

namespace MealsOnWheels.Data.Repository.PageSetting.MealPrice
{

<<<<<<< HEAD
    public class MealPriceRepository : MowRepository<MowMealPriceNew>, IMealPriceRepository
    {
        private readonly MowContext context;
        private const int _duplicateErrorCode = -1;

        public MealPriceRepository(MowContext dbContext) : base(dbContext) => context = dbContext;

        public async Task<long> CreateOrUpdateMealPrice(MealPriceRequestDto dto, CancellationToken ct)
        {
            if (await IsDuplicateMealPrice(dto.Id, dto.MowKitchenId, dto.CostCentre, ct))
                return _duplicateErrorCode;

            MowMealPriceNew? model;
            if (dto.Id > 0)
            {
                model = await context.MowMealPricesNew
                    .FirstOrDefaultAsync(x => x.MyRowId == dto.Id, ct);

                if (model == null)
                    throw new Exception("Meal Price record not found");

                model.ModifiedDate = DateTime.Now;
                model.ModifiedBy = dto.ModifiedBy;

                model.MowKitchenId = dto.MowKitchenId;
                model.District = dto.District;
                model.Kitchen = dto.Kitchen;
                model.CostCentre = dto.CostCentre;
                model.UnitSellingPrice = dto.UnitSellingPrice;

                context.MowMealPricesNew.Update(model);
            }
            else
            {
                var lastMealPriceId = await context.MowMealPricesNew
                    .MaxAsync(x => (int?)x.MowMealPriceId) ?? 0;

                model = new MowMealPriceNew
                {
                    MowMealPriceId = lastMealPriceId + 1,
                    CreateDate = DateTime.Now,
                    CreatedBy = dto.CreatedBy
                };

                model.MowKitchenId = dto.MowKitchenId;
                model.District = dto.District;
                model.Kitchen = dto.Kitchen;
                model.CostCentre = dto.CostCentre;
                model.UnitSellingPrice = dto.UnitSellingPrice;

                await context.MowMealPricesNew.AddAsync(model, ct);
            }

            await context.SaveChangesAsync(ct);
            return model.MyRowId;
        }

        private async Task<bool> IsDuplicateMealPrice(long? id, long kitchenId, string costCentre, CancellationToken ct)
        {
            return await context.MowMealPricesNew.AnyAsync(x =>
                x.MowKitchenId == kitchenId &&
                x.CostCentre == costCentre &&
                x.MyRowId != (id ?? 0),             
                ct);
        }

        public async Task<(IList<MealPriceResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildFilterQuery(search, isActive);

            var paginationInformation = new PaginationInformation(
                query.Count(),
                paginationRequestDto.PageNo,
                paginationRequestDto.PageSize
            );

=======
    public class MealPriceRepository : MowRepository<MowMealPrice>, IMealPriceRepository
    {

        private readonly MowContext context;

        public MealPriceRepository(MowContext dbContext) : base(dbContext) => context = dbContext;

        public async Task<long> CreateOrUpdateMealPrice(MealPriceRequestDto data, CancellationToken ct)
        {
            try
            {
                // Check for duplicate MealCategory
                if (await IsDuplicateMealCategory(data.MealCategory, data.Id, ct))
                {
                    return -1; // Indicate duplicate ReferrerName
                }

                // Retrieve existing entity or create a new one
                var model = await GetOrCreateMealPriceEntity(data.Id, ct);

                // Update entity properties
                UpdateMealPriceProperties(model, data);

                if (model.Id == 0)
                {
                    model.CreatedDate = DateTime.Now;
                    await Add(model, ct); // Create new entity
                }
                else
                {
                    model.UpdatedOn = DateTime.Now;
                    await Update(model, ct); // Update existing entity
                }

                await context.SaveChangesAsync(ct);
                return model.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreateOrUpdateMealPrice: {ex.Message}");
                return 0; // Indicate failure
            }
        }
        private async Task<bool> IsDuplicateMealCategory(string? mealCategory, long id, CancellationToken ct)
        {
            return await context.MowMealPrices
                .AnyAsync(mp => mp.MealCategory == mealCategory && mp.Id != id, ct);
        }

        private async Task<MowMealPrice> GetOrCreateMealPriceEntity(long id, CancellationToken ct)
        {
            return await context.MowMealPrices
                .FirstOrDefaultAsync(mp => mp.Id == id, ct) ?? new MowMealPrice();
        }
        private void UpdateMealPriceProperties(MowMealPrice model, MealPriceRequestDto data)
        {
            model.MealCategory = data.MealCategory;
            model.UpdatedBy = data.UpdatedBy;
            model.SystemOwner = data.SystemOwner;
            model.SystemChangedBy = data.SystemOwner;
            model.RecipeAmount = data.RecipeAmount;
            model.SubsidyAmount = data.SubsidyAmount;
            model.TotalAmount = data.TotalAmount;
            model.ChangedDate = DateTime.Now;
        }



        public async Task<(IList<MealPriceResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search, searchDto, isActive);
            query = query.OrderBy(v => v.MealCategory);
            var paginationInformation = new PaginationInformation(query.Count(), paginationRequestDto.PageNo, paginationRequestDto.PageSize);
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }
<<<<<<< HEAD

        private IQueryable<MealPriceResponseDto> BuildFilterQuery(string? search, bool showOnlyActive)
        {
            var query =
                from mp in context.MowMealPricesNew
                join k in context.MowKitchens on mp.MowKitchenId equals k.Id
                select new MealPriceResponseDto
                {
                    MyRowId = mp.MyRowId,
                    MowMealPriceId = mp.MowMealPriceId,
                    MowKitchenId = mp.MowKitchenId,
                    District = mp.District,
                    Kitchen = mp.Kitchen,
                    CostCentre = mp.CostCentre,
                    UnitSellingPrice = mp.UnitSellingPrice,
                    CreateDate = mp.CreateDate,
                    CreatedBy = mp.CreatedBy,
                    ModifiedDate = mp.ModifiedDate,
                    ModifiedBy = mp.ModifiedBy,
                    KitchenStatus = k.Status
                };

            if (showOnlyActive)
            {
                query = query.Where(x =>
                    x.KitchenStatus.Equals("Active", StringComparison.OrdinalIgnoreCase)
                );
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x => x.District.Contains(search) || x.Kitchen.Contains(search) || x.CostCentre.Contains(search)
                );
            }

            return query.OrderBy(x => x.District).ThenBy(x => x.Kitchen);
=======
        private IQueryable<MealPriceResponseDto> BuildTemplateSearchQuery(string? search, string? searchDto, bool isActive)
        {
            var query = from app in context.MowMealPrices 
                        orderby app.MealCategory ascending
                        select new MealPriceResponseDto
                        {
                            Id = app.Id,
                            MealCategory =app.MealCategory, 
                            CreatedDate = app.CreatedDate,
                            SystemOwner = app.SystemOwner,
                            RecipeAmount = app.RecipeAmount,
                            SubsidyAmount = app.SubsidyAmount,  
                            SystemChangedBy = app.SystemChangedBy,
                            TotalAmount = app.TotalAmount,  
                            UpdatedBy = app.UpdatedBy,
                        };
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.MealCategory!.Contains(search.Trim()));
            }
            if (!string.IsNullOrEmpty(searchDto))
            {
                query = query.Where(u => u.MealCategory!.Contains(searchDto.Trim()));
            }
            return query;
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        }

        public async Task<MealPriceResponseDto> GetById(RequestIdDto data, CancellationToken ct)
        {
<<<<<<< HEAD
            var model = await context.MowMealPricesNew
                .Where(app => app.MowKitchenId == data.Id)
                .Join(context.MowKitchens,
                      mp => mp.MowKitchenId,
                      k => k.Id,
                      (mp, k) => new MealPriceResponseDto
                      {
                          MyRowId = mp.MyRowId,
                          MowMealPriceId = mp.MowMealPriceId,
                          MowKitchenId = mp.MowKitchenId,
                          District = mp.District,
                          Kitchen = mp.Kitchen,
                          CostCentre = mp.CostCentre,
                          UnitSellingPrice = mp.UnitSellingPrice,
                          CreateDate = mp.CreateDate,
                          CreatedBy = mp.CreatedBy,
                          ModifiedDate = mp.ModifiedDate,
                          ModifiedBy = mp.ModifiedBy,
                          KitchenStatus = k.Status
                      })
                .FirstOrDefaultAsync(ct);

            return model ?? new MealPriceResponseDto();
=======
            var applicationModel = await context.MowMealPrices
               .Where(app => app.Id == data.Id)
               .Select(app => new MealPriceResponseDto
               {
                   Id = app.Id,
                   MealCategory = app.MealCategory,
                   CreatedDate = app.CreatedDate,
                   SystemOwner = app.SystemOwner,
                   RecipeAmount = app.RecipeAmount,
                   SubsidyAmount = app.SubsidyAmount,
                   SystemChangedBy = app.SystemChangedBy,
                   TotalAmount = app.TotalAmount,
                   UpdatedBy = app.UpdatedBy
               })
               .FirstOrDefaultAsync(ct);

            return applicationModel ?? new MealPriceResponseDto();
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        }

        public async Task<bool> DeleteMealPrice(long id, CancellationToken ct)
        {
<<<<<<< HEAD
            var entity = await context.MowMealPricesNew.FirstOrDefaultAsync(x => x.MowKitchenId == id, ct);
            if (entity == null)
                return false;

            context.MowMealPricesNew.Remove(entity);
            await context.SaveChangesAsync(ct);

            return true;
        }
=======
            var referrer = await context.MowMealPrices.FindAsync(new object[] { id }, ct);
            if (referrer != null)
            {
                context.Remove(referrer);
                await context.SaveChangesAsync(ct);
                return true;
            }
            else
            {
                return false;
            }
        }

>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
    }
}
