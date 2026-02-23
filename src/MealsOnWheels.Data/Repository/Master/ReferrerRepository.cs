using Microsoft.EntityFrameworkCore;
using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Data.MowModels;
using static MealsOnWheels.Data.RequestEnum.RequestEnum;

namespace MealsOnWheels.Data.Repository.Master
{
    public class ReferrerRepository : MowRepository<MowReferralSource>, IReferrerRepository
    {
        private readonly MowContext context;

        public ReferrerRepository(MowContext dbContext) : base(dbContext)
        {
            context = dbContext;
        }

        public async Task<long> CreateOrUpdateReferrer(ReferrerDto data, CancellationToken ct)
        {
            try
            {
                // Check for duplicate ReferrerName
                if (await IsDuplicateReferrerName(data.ReferrerName, data.Id, ct))
                {
                    return -1; // Indicate duplicate ReferrerName
                }

                // Retrieve existing entity or create a new one
                var model = await GetOrCreateReferrerEntity(data.Id, ct);

                // Update entity properties
                UpdateReferrerProperties(model, data);

                if (model.Id == 0)
                {
                    model.CreatedDate = DateTime.Now;
                    model.Status = StatusType.ActiveStatus.GetDescription();
                    await Add(model, ct); // Create new entity
                }
                else
                {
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

        // Helper method to check for duplicate ReferrerName
        private async Task<bool> IsDuplicateReferrerName(string referrerName, long id, CancellationToken ct)
        {
            return await context.MowReferralSources
                .AnyAsync(d => d.ReferrerName == referrerName && d.Id != id, ct);
        }

        // Helper method to retrieve or create a new Referrer entity
        private async Task<MowReferralSource> GetOrCreateReferrerEntity(long id, CancellationToken ct)
        {
            return await context.MowReferralSources
                .FirstOrDefaultAsync(d => d.Id == id, ct) ?? new MowReferralSource();
        }

        // Helper method to update Referrer properties
        private void UpdateReferrerProperties(MowReferralSource model, ReferrerDto data)
        {
            model.ReferrerName = data.ReferrerName;
            model.Status = data.Status;
            model.SystemOwner = data.CreatedBy;
            model.SystemChangedBy = data.CreatedBy;
            model.CreatedDate = data.CreatedOn;
            model.ChangedDate = data.CreatedOn;
        }


        public async Task<MowReferralSource> GetById(RequestIdDto data, CancellationToken ct)
        {
            var applicationModel = await context.MowReferralSources
                .FirstOrDefaultAsync(app => app.Id == data.Id, ct);
            return applicationModel ?? new MowReferralSource();
        }

        public async Task DeactivateReferrer(long id, CancellationToken ct)
        {
            var referrer = await context.MowReferralSources.FindAsync(new object[] { id }, ct);
            if (referrer != null)
            {
                referrer.Status = StatusType.InActiveStatus.GetDescription();
                context.MowReferralSources.Update(referrer);
                await context.SaveChangesAsync(ct);
            }
        }



        public async Task<(IList<ReferrerResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search, searchDto, isActive);
            query = query.OrderBy(v => v.ReferrerName);
            var paginationInformation = new PaginationInformation(query.Count(), paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }
        private IQueryable<ReferrerResponseDto> BuildTemplateSearchQuery(string? search, string? searchDto, bool isActive)
        {
            var query = from app in context.MowReferralSources 
                        orderby app.ReferrerName ascending
                        select new ReferrerResponseDto
                        {
                            Id = app.Id,
                            ReferrerName = app.ReferrerName!,
                            SystemOwner = app.SystemOwner,
                            ChangedDate = app.ChangedDate,
                            Createddate = app.CreatedDate,
                            SystemChangedBy = app.SystemChangedBy,
                            Status = app.Status!,
                            ReferrerId = app.ReferrerId
                        };
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.ReferrerName!.ToLower().Trim().Contains(search.Trim().ToLower()));
            }
            if (!string.IsNullOrEmpty(searchDto))
            {
                query = query.Where(u => u.ReferrerName!.ToLower().Trim().Contains(searchDto.ToLower().Trim()));
            }
            if (isActive)
            {
                query = query.Where(u => u.Status!.Equals(StatusType.ActiveStatus.GetDescription()));
            }
            return query;
        }



        public async Task<List<MowReferralSource>> GetAllReferrersByStatus(string isActive, CancellationToken ct)
        {
            return await context.MowReferralSources.Where(r => r.Status == isActive).ToListAsync(ct);
        }

        public async Task<long> GetMaxReferralIdAsync(CancellationToken ct)
        {
            try
            {
                // Fetch the maximum ReferralId value, ensuring null values are ignored  
                var maxReferralId = await context.MowReferralSources
                    .Where(r => r.ReferrerId.HasValue) // Ensure ReferralId is not null  
                    .MaxAsync(r => r.ReferrerId!.Value, ct); // Use MaxAsync with a selector to get the maximum value  

                return maxReferralId;
            }
            catch (InvalidOperationException)
            {
                // Handle the case where there are no records in the table  
                return 0;
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)  
                Console.WriteLine($"An error occurred while retrieving the maximum ReferralId: {ex.Message}");
                throw;
            }
        }

    }
}
