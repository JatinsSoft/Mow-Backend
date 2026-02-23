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
    public class DhbRepository: MowRepository<MowDhb>, IDhbRepository
    {

        private readonly MowContext context;

        public DhbRepository(MowContext dbContext) : base(dbContext) => context = dbContext;

        public async Task<long> CreateOrUpdateDhb(DhbRequestDto data, CancellationToken ct)
        {
            try
            {
                // Check for duplicate DhbName
                if (await IsDuplicateDhbName(data.DhbName, data.Id, ct))
                {
                    return -1; // Indicate duplicate DhbName
                }
                

                // Retrieve existing entity or create a new one
                var model = await GetOrCreateDhbEntity(data.Id, ct);

                // Update entity properties
                UpdateDhbProperties(model, data);

                if (model.Id == 0)
                {
                    model.CreatedDate = DateTime.Now;
                    model.Status = StatusType.ActiveStatus.GetDescription();
                    await Add(model, ct); // Create new entity

                    // Add DhbCity if CityId is provided
                    if (data.CityId > 0)
                    {
                        await AddDhbCity(model.Id, data.CityId, ct);
                    }
                }
                else
                {
                    await Update(model, ct);

                    // Update DhbCity if it exists
                    await UpdateDhbCity(model.Id, data.CityId, ct);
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

        // Helper method to check for duplicate DhbName
        private async Task<bool> IsDuplicateDhbName(string? dhbName, long id, CancellationToken ct)
        {
            return await context.MowDhbs
                .AnyAsync(d => d.DhbName == dhbName && d.Id != id, ct);
        }
        private async Task<bool> IsDuplicateEmailId(string? emailId, long id, CancellationToken ct)
        {
            return await context.MowDhbs
                .AnyAsync(d => d.EmailId!.ToLower() == emailId!.ToLower() && d.Id != id, ct);
        }

        // Helper method to retrieve or create a new Dhb entity
        private async Task<MowDhb> GetOrCreateDhbEntity(long id, CancellationToken ct)
        {
            return await context.MowDhbs
                .FirstOrDefaultAsync(d => d.Id == id, ct) ?? new MowDhb();
        }

        // Helper method to update Dhb properties
        private void UpdateDhbProperties(MowDhb model, DhbRequestDto data)
        {
            model.DhbName = data.DhbName;
            model.Address = data.Address;
            model.AlternateCno = data.AlternateCno;
            model.SystemOwner = data.SystemOwner;
            model.EmailId = data.EmailId;
            model.Status = data.Status;
            model.PrimaryCno = data.PrimaryCno;
            model.ZipCode = data.Zipcode;
            model.ChangedDate = DateTime.Now;
        }

        // Helper method to add a new DhbCity
        private async Task AddDhbCity(long dhbId, long cityId, CancellationToken ct)
        {
            var cityData = new MowDhbCity
            {
                MowDhbId = dhbId,
                MowCityId = cityId
            };
            await context.MowDhbCities.AddAsync(cityData, ct);
        }

        // Helper method to update an existing DhbCity
        private async Task UpdateDhbCity(long dhbId, long cityId, CancellationToken ct)
        {
            // Remove all existing city associations for this DHB
            var existingDhbCities = await context.MowDhbCities
                .Where(dc => dc.MowDhbId == dhbId)
                .ToListAsync(ct);

            if (existingDhbCities.Any())
            {
                context.MowDhbCities.RemoveRange(existingDhbCities);
                // Do not call SaveChanges here; let the caller handle it
            }

            // Add the new association if a valid cityId is provided
            if (cityId > 0)
            {
                var cityData = new MowDhbCity
                {
                    MowDhbId = dhbId,
                    MowCityId = cityId
                };
                await context.MowDhbCities.AddAsync(cityData, ct);
            }
        }



        public async Task<(IList<DhbResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search, searchDto, isActive);
            query = query.OrderBy(v => v.DhbName);
            var paginationInformation = new PaginationInformation(query.Count(), paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }
        private IQueryable<DhbResponseDto> BuildTemplateSearchQuery(string? search, string? searchDto, bool isActive)
        {
            var query = from app in context.MowDhbs
                        join dhbCity in context.MowDhbCities on app.Id equals dhbCity.MowDhbId
                        join city in context.MowCities on dhbCity.MowCityId equals city.Id
                        orderby app.DhbName ascending
                        select new DhbResponseDto
                        {
                            Id = app.Id,
                            DhbName = app.DhbName,
                            Status = app.Status,
                            PrimaryCno = app.PrimaryCno,
                            AlternateCno = app.AlternateCno,
                            Address = app.Address,
                            EmailId = app.EmailId,
                            Zipcode = app.ZipCode,
                            CreatedDate = app.CreatedDate,
                            CityName = city!.Name!,
                            SystemOwner = app.SystemOwner,
                            CityId = city.Id
                        };
            if (!string.IsNullOrEmpty(search))
            {
                // Check if the search text is an email (contains '@')
           
                query  = query.Where(u => (u.EmailId != null && u.EmailId.Trim().ToLower().Contains(search.Trim().ToLower())) ||
                          (u.DhbName != null && u.DhbName.Trim().ToLower().Contains(search.Trim().ToLower())));
            }
            if (!string.IsNullOrEmpty(searchDto))
            {
                query = query.Where(u => u.DhbName!.Contains(searchDto.Trim()));
            }
            if (isActive)
            {
                query = query.Where(u => u.Status!.Equals(StatusType.ActiveStatus.GetDescription()));
            }
            return query;
        }
        
        public async Task<DhbResponseDto> GetById(RequestIdDto data, CancellationToken ct)
        {
            var applicationModel = await context.MowDhbs
               .Where(app => app.Id == data.Id)
               .Select(app => new DhbResponseDto
               {
                   Id = app.Id,
                   DhbName = app.DhbName,
                   Status = app.Status,
                   PrimaryCno = app.PrimaryCno,
                   AlternateCno = app.AlternateCno,
                   Address = app.Address,
                   DhbId = app.DhbId ?? 0,
                   EmailId = app.EmailId,
                   Zipcode = app.ZipCode,
                   CreatedDate = app.CreatedDate,
                   CityName = context.MowDhbCities
                       .Where(dc => dc.MowDhbId == app.Id)
                       .Join(context.MowCities, dc => dc.MowCityId, c => c.Id, (dc, c) => c.Name)
                       .FirstOrDefault() ?? string.Empty, // Handle null value
                   CityId = context.MowDhbCities
                       .Where(dc => dc.MowDhbId == app.Id)
                       .Select(dc => dc.MowCityId)
                       .FirstOrDefault()    
               })
               .FirstOrDefaultAsync(ct);

            return applicationModel ?? new DhbResponseDto();
        }

        public async Task<bool> DeactivateDhb(long id, CancellationToken ct)
        {
            var referrer = await context.MowDhbs.FindAsync(new object[] { id }, ct);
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
        public async Task<long> GetMaxDhbIdAsync(CancellationToken ct)
        {
            try
            {
                // Fetch the maximum DhbId value, ensuring null values are ignored
                var maxDhbId = await context.MowDhbs
                    .Where(d => d.DhbId.HasValue) // Ensure DhbId is not null
                    .MaxAsync(d => d.DhbId!.Value, ct);

                return maxDhbId;
            }
            catch (InvalidOperationException)
            {
                // Handle the case where there are no records in the table
                return 0;
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                Console.WriteLine($"An error occurred while retrieving the maximum DhbId: {ex.Message}");
                throw;
            }
        }
    }
}
