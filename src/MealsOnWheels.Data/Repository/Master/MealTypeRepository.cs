using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.PageSetting.MealType;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.EntityFrameworkCore;
using static MealsOnWheels.Data.RequestEnum.RequestEnum;


namespace MealsOnWheels.Data.Repository.PageSetting.MealType
{

    public class MealTypeRepository : MowRepository<MowMealType>, IMealTypeRepository
    {

        private readonly MowContext context;

        public MealTypeRepository(MowContext dbContext) : base(dbContext) => context = dbContext;

        public async Task<long> CreateOrUpdateMealType(MealTypeRequestDto data, CancellationToken ct)
        {
            try
            {
                if (await IsDuplicateMealType(data.MealName, data.Id, ct))
                {
                    return -1;
                }

                MowMealType model = await context.MowMealTypes.FirstOrDefaultAsync(d => d.Id == data.Id, ct) ?? new MowMealType();
                model.MealCategory = data.MealCategory;
                model.SystemOwner = data.SystemOwner;
                model.SystemChangedBy = data.SystemOwner;
                model.MealName = data.MealName;
                model.IsSpl = data.IsSpl;
                model.ShortName = data.ShortName;
                model.Status = data.Status;
                model.ChangedDate = DateTime.Now;

                if (model.Id == 0)
                {
                    model.CreatedDate = DateTime.Now;
                    model.Status = "Active";
                    await Add(model, ct); // create 

                }
                else
                {
                    model.ChangedDate = DateTime.Now;
                    await Update(model, ct);
                }

                await context.SaveChangesAsync(ct);
                return model.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return 0;
        }

        private async Task<bool> IsDuplicateMealType(string? mealName, long id, CancellationToken ct)
        {
            return await context.MowMealTypes
                .AnyAsync(d => d.MealName == mealName && d.Id != id, ct);
        }
        public async Task<(IList<MealTypeResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search, searchDto, isActive);
            query = query.OrderBy(v => v.MealCategory);
            var paginationInformation = new PaginationInformation(query.Count(), paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }
        private IQueryable<MealTypeResponseDto> BuildTemplateSearchQuery(string? search, string? searchDto, bool isActive)
        {
            var query = from app in context.MowMealTypes
                        orderby app.MealCategory ascending
                        select new MealTypeResponseDto
                        {
                            Id = app.Id,
                            MealCategory = app.MealCategory,
                            CreatedDate = app.CreatedDate,
                            SystemOwner = app.SystemOwner,
                            IsSpl = app.IsSpl,
                            ShortName = app.ShortName,
                            Status = app.Status,
                            MealId = app.MealId,
                            MealName = app.MealName,


                        };
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.MealName!.Contains(search.Trim()));
            }
            if (!string.IsNullOrEmpty(searchDto))
            {
                query = query.Where(u => u.MealName!.Contains(searchDto.Trim()));
            }
            if (isActive)
            {
                query = query.Where(u => u.Status!.Equals(StatusType.ActiveStatus.GetDescription()));
            }
            return query;
        }

        public async Task<MealTypeResponseDto> GetById(RequestIdDto data, CancellationToken ct)
        {
            var applicationModel = await context.MowMealTypes
               .Where(app => app.Id == data.Id)
               .Select(app => new MealTypeResponseDto
               {
                   Id = app.Id,
                   MealCategory = app.MealCategory,
                   CreatedDate = app.CreatedDate,
                   SystemOwner = app.SystemOwner,
                   MealName = app.MealName,
                   IsSpl = app.IsSpl,
                   MealId = app.MealId,
                   ShortName = app.ShortName,
                   Status = app.Status,
               })
               .FirstOrDefaultAsync(ct);

            return applicationModel ?? new MealTypeResponseDto();
        }

        public async Task<bool> DeleteMealType(long id, CancellationToken ct)
        {
            var referrer = await context.MowMealTypes.FindAsync(new object[] { id }, ct);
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
