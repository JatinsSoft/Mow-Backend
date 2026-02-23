using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Client;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.EntityFrameworkCore;


namespace MealsOnWheels.Data.Repository.Client
{
    public class CallLogsRepository : MowRepository<MowCallLog>, ICallLogsRepository
    {
        private readonly MowContext context;

        public CallLogsRepository(MowContext dbContext) : base(dbContext) => context = dbContext;


        public async Task<long> AddCallLog(CallLogRequestDto data, CancellationToken ct)
        {
            try
            {
                MowCallLog model = await context.MowCallLogs.FirstOrDefaultAsync(d => d.Id == data.Id, ct) ?? new MowCallLog();
                if (model.Id == 0)
                {
                    model.Details = data.Details;
                    model.DateTime = DateTime.Now;
                    model.IncidentDate = data.IncidenDate;
                    model.CreatedDate = DateTime.Now;
                    model.ChangedDate = DateTime.Now;
                    model.SystemChangedBy = data.SystemOwner;
                    model.SystemOwner = data.SystemOwner;
                    await Add(model, ct); // create 
                    if (data.ClientId > 0)
                    {
                        MowCallLogsClient cityData = new MowCallLogsClient()
                        {
                            MowCallLogsId = model.Id,
                            MowClientId = data.ClientId
                        };
                        await context.MowCallLogsClients.AddAsync(cityData, ct);
                    }
                }
                else
                {
                    model.Details = data.Details;
                    model.IncidentDate = data.IncidenDate;
                    model.DateTime = DateTime.Now;
                    model.DateTime = DateTime.Now;
                    model.ChangedDate = DateTime.Now;
                    model.SystemChangedBy = data.SystemOwner;
                    model.SystemOwner = data.SystemOwner;
                    await Update(model, ct); // create 
                    await context.SaveChangesAsync(ct);

                }
                var client = context.MowClients.FirstOrDefault(d => d.UserId == data.ClientId);
                if (client != null)
                {
                    client!.ModifyDate = DateTime.Now;
                    context.MowClients.Update(client);                     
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

        public async Task<List<CallLogDto>> GetCallLogsByClientId(RequestIdDto idDto, CancellationToken ct)
        {
            var callLogs = await context.MowCallLogs
                .Where(cl => cl.SystemOwner == idDto.Id)
                .ToListAsync(ct);

            return callLogs.Select(cl => new CallLogDto
            {
                Id = cl.Id,
                CallLogId = cl.CalllogId,
                DateTime = cl.DateTime,
                Details = cl.Details,
                CreatedDate = cl.CreatedDate,
                ChangedDate = cl.ChangedDate,
                SystemOwner = cl.SystemOwner,
                SystemChangedBy = cl.SystemChangedBy,
                IncidentDate = cl.IncidentDate,
                CallLogFutureDate = cl.CalllogFutureDate
            }).ToList();
        }


        public async Task<(IList<CallLogDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search,
                string? startDate, string? endDate, long createdBy, CancellationToken ct)
        {
            DateTime? parsedStartDate = null;
            DateTime? parsedEndDate = null;

            if (!string.IsNullOrEmpty(startDate))
            {
                parsedStartDate = DateTime.ParseExact(startDate, "yyyy-MM-dd", null);
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                parsedEndDate = DateTime.ParseExact(endDate, "yyyy-MM-dd", null);
            }

            var query = BuildTemplateSearchQuery(search, searchDto, parsedStartDate, parsedEndDate, createdBy);
            var totalCount = await query.CountAsync(ct);
            var paginationInformation = new PaginationInformation(totalCount, paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }

        private IQueryable<CallLogDto> BuildTemplateSearchQuery(string? search, string? searchDto, DateTime? startDate, DateTime? endDate, long? clientId = null)
        {
            // Step 1: Get CallLogIds from MowCallLogsClient if clientId is provided
            IQueryable<long> callLogIdsQuery = null!;
            if (clientId.HasValue)
            {
                callLogIdsQuery = context.MowCallLogsClients
                    .Where(clc => clc.MowClientId == clientId.Value)
                    .Select(clc => clc.MowCallLogsId);
            }

            // Step 2: Build query for MowCallLogs
            var query = from app in context.MowCallLogs
                        where !clientId.HasValue || callLogIdsQuery.Contains(app.Id) // Filter by CallLogIds if clientId is provided
                        orderby app.CreatedDate descending
                        select new CallLogDto
                        {
                            Id = app.Id,
                            CreatedDate = app.CreatedDate,
                            SystemOwner = app.SystemOwner,
                            SystemChangedBy = app.SystemChangedBy,
                            Details = app.Details,
                            ChangedDate = app.ChangedDate,
                            CallLogFutureDate = app.CalllogFutureDate,
                            CallLogId = app.CalllogId,
                            DateTime = app.DateTime,
                            IncidentDate = app.IncidentDate,
                            UpdateByEmail = context.SystemUsers
                                .Where(dc => dc.Id == app.SystemChangedBy)
                                .Select(dc => dc.Name)
                                .FirstOrDefault() ?? string.Empty // Handle null value
                        };

            // Step 3: Apply search filters
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.Details != null && u.Details.Contains(search.Trim()));
            }

            if (!string.IsNullOrEmpty(searchDto))
            {
                query = query.Where(u => u.Details != null && u.Details.Contains(searchDto.Trim()));
            }

            // Step 4: Apply date range filters
            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(u => u.ChangedDate.HasValue &&
                                         u.ChangedDate.Value.Date >= startDate.Value.Date &&
                                         u.ChangedDate.Value.Date <= endDate.Value.Date);
            }
            else if (startDate.HasValue)
            {
                query = query.Where(u => u.ChangedDate.HasValue &&
                                         u.ChangedDate.Value.Date >= startDate.Value.Date);
            }
            else if (endDate.HasValue)
            {
                query = query.Where(u => u.ChangedDate.HasValue &&
                                         u.ChangedDate.Value.Date <= endDate.Value.Date);
            }

            return query;
        }


        public async Task<bool> DeleteCallLog(DeleteCallLogDto data, CancellationToken ct)
        {
            var callLog = await context.MowCallLogs.FindAsync(new object[] { data.CallLogId }, ct);
            if (callLog != null)
            {
                context.Remove(callLog);
                var client = context.MowClients.FirstOrDefault(d => d.UserId == data.ClientId);
                if (client != null)
                {
                    client!.ModifyDate = DateTime.Now;
                    context.MowClients.Update(client);
                }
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
