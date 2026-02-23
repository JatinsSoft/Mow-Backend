using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.EntityFrameworkCore;
using static MealsOnWheels.Data.RequestEnum.RequestEnum;
namespace MealsOnWheels.Data.Repository.Master
{
    public class CityRepository : MowRepository<MowCity>, ICityRepository
    {
        private readonly MowContext context;
        public CityRepository(MowContext dbContext) : base(dbContext) => context = dbContext;
        public async Task<long> CreateOrUpdateCity(CityRequestDto entity, CancellationToken ct)
        {
            try
            {
                if (await IsDuplicateCityName(entity.Name, entity.Id, ct))
                {
                    return -1; 
                }

                MowCity model = await context.MowCities.FirstOrDefaultAsync(d => d.Id == entity.Id, ct) ?? new MowCity();

                model.Name = entity.Name;
                model.SystemOwner = entity.SystemOwner;
                model.SystemChangedBy = entity.SystemOwner;
                model.Status = entity.Status;
                model.ChangedDate = DateTime.Now;

                if (model.Id == 0)
                {
                    model.CreatedDate = DateTime.Now;
                    await Add(model, ct);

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

        private async Task<bool> IsDuplicateCityName(string? cityName, long id, CancellationToken ct)
        {
            return await context.MowCities
                .AnyAsync(d => d.Name == cityName && d.Id != id, ct);
        }
        public async Task<(IList<CityResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search, searchDto, isActive);
            query = query.OrderBy(v => v.Name);
            var paginationInformation = new PaginationInformation(query.Count(), paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }
        private IQueryable<CityResponseDto> BuildTemplateSearchQuery(string? search, string? searchDto, bool isActive)
        {
            var query = from app in context.MowCities
                        orderby app.Name ascending
                        select new CityResponseDto
                        {
                            Id = app.Id,
                            Name = app.Name,
                            CreatedDate = app.CreatedDate,
                            SystemOwner = app.SystemOwner,
                            Status = app.Status,
                        };

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.Name!.Contains(search.Trim()));
            }
            if (!string.IsNullOrEmpty(searchDto))
            {
                query = query.Where(u => u.Name!.Contains(searchDto.Trim()));
            }
            if (isActive)
            {
                query = query.Where(u => u.Status!.Equals(StatusType.ActiveStatus.GetDescription()));
            }
            return query;
        }

        public async Task<CityResponseDto> GetById(RequestIdDto dto, CancellationToken ct)
        {
            try
            {
                if (dto == null || dto.Id <= 0)
                {
                    throw new ArgumentException("Invalid Id provided.");
                }

                var applicationModel = await context.MowCities
                    .Where(app => app.Id == dto.Id)
                    .Select(app => new CityResponseDto
                    {
                        Id = app.Id,
                        Name = app.Name,
                        CreatedDate = app.CreatedDate,
                        SystemOwner = app.SystemOwner,
                        Status = app.Status,
                    })
                    .FirstOrDefaultAsync(ct);

                if (applicationModel == null)
                {
                    Console.WriteLine($"City with Id {dto.Id} not found.");
                    return new CityResponseDto
                    {
                        Id = 0,
                        Name = null,
                        Status = null,
                        SystemOwner = null
                    }; // Return a default response instead of throwing an exception.
                }

                return applicationModel;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteCity(long id, CancellationToken ct)
        {
            var referrer = await context.MowCities.FindAsync(new object[] { id }, ct);
            if (referrer != null)
            {
                referrer.Status = StatusType.InActiveStatus.GetDescription();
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
