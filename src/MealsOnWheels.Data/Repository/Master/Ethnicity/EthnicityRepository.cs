using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Master.Ethnicity;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.EntityFrameworkCore;

namespace MealsOnWheels.Data.Repository.Master.Ethnicity
{
    public class EthnicityRepository : MowRepository<MowEthnicity>, IEthnicityRepository
    {

        private readonly MowContext context;

        public EthnicityRepository(MowContext dbContext) : base(dbContext) => context = dbContext;

        public async Task<long> CreateOrUpdateEthnicity(EthnicityRequestDataDto data, CancellationToken ct)
        {
            try
            {
                // Validate unique Name
                if (await IsDuplicateName(data.Name, data.Id, ct))
                {
                    return -1; // Indicate duplicate Name
                }

                // Retrieve existing entity or create a new one
                var model = await GetOrCreateEntity(data.Id, ct);

                // Update entity properties
                model.Name = data.Name;
                model.SystemOwner = data.SystemOwner;

                if (model.Id == 0)
                {
                    model.CreatedDate = DateTime.Now;
                    await Add(model, ct); // Create new entity
                }
                else
                {
                    model.SystemChangedBy = data.SystemOwner;
                    model.ChangedDate = DateTime.Now;
                    await Update(model, ct); // Update existing entity
                }

                await context.SaveChangesAsync(ct);
                return model.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0; // Indicate failure
            }
        }

        // Helper method to check for duplicate Name
        private async Task<bool> IsDuplicateName(string? name, long id, CancellationToken ct)
        {
            return await context.MowEthnicities
                .AnyAsync(d => d.Name == name && d.Id != id, ct);
        }

        // Helper method to retrieve or create a new entity
        private async Task<MowEthnicity> GetOrCreateEntity(long id, CancellationToken ct)
        {
            return await context.MowEthnicities
                .FirstOrDefaultAsync(d => d.Id == id, ct) ?? new MowEthnicity();
        }



        public async Task<(IList<EthnicityResponseDataDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search, searchDto, isActive);
            query = query.OrderBy(v => v.Name);
            var totalCount = await query.CountAsync(ct);
            var paginationInformation = new PaginationInformation(totalCount, paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }
        private IQueryable<EthnicityResponseDataDto> BuildTemplateSearchQuery(string? search, string? searchDto, bool isActive)
        {
            var query = from app in context.MowEthnicities
                        orderby app.Name ascending
                        select new EthnicityResponseDataDto
                        {
                            Id = app.Id,
                            CreatedDate = app.CreatedDate,
                            SystemOwner = app.SystemOwner,
                            SystemChangedBy = app.SystemChangedBy,
                            Name = app.Name,
                            ChangedDate = app.ChangedDate
                        };
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.Name!.Contains(search.Trim()));
            }
            if (!string.IsNullOrEmpty(searchDto))
            {
                query = query.Where(u => u.Name!.Contains(searchDto.Trim()));
            }
            return query;
        }

        public async Task<EthnicityResponseDataDto> GetById(RequestIdDto data, CancellationToken ct)
        {
            var applicationModel = await context.MowEthnicities
               .Where(app => app.Id == data.Id)
               .Select(app => new EthnicityResponseDataDto
               {
                   Id = app.Id,
                   CreatedDate = app.CreatedDate,
                   SystemOwner = app.SystemOwner,
                   SystemChangedBy = app.SystemChangedBy,
                   ChangedDate = app.ChangedDate,
                   Name = app.Name
               })
               .FirstOrDefaultAsync(ct);

            return applicationModel ?? new EthnicityResponseDataDto();
        }

        public async Task<bool> DeleteEthnicity(long id, CancellationToken ct)
        {
            var ethencityData = await context.MowEthnicities.FindAsync(new object[] { id }, ct);
            if (ethencityData != null)
            {
                context.Remove(ethencityData);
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
