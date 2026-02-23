using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Data.IRepository.Client;
using Microsoft.EntityFrameworkCore;
using MealsOnWheels.Shared.DTO.Client.Exception;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.DataCommonHelper;
using System.Globalization;
using static MealsOnWheels.Shared.Enums.Enum;
using MySql.Data.MySqlClient;

namespace MealsOnWheels.Data.Repository.Client
{
    public class ExceptionRepository : MowRepository<SmartqException>, IExceptionRepository
    {
        private readonly MowContext _context;

        public ExceptionRepository(MowContext dbContext) : base(dbContext) => _context = dbContext;

        public async Task<long> CreateOrUpdateException(ExceptionResquestDto entity, CancellationToken ct)
        {
            long exceptionId = 0;
            try
            {
                SmartqException? exception = null;
                if (entity == null)
                {
                    throw new ArgumentException("No exceptions data provided");
                }
                if (entity.Exception.Id > 0)
                {
                    exceptionId = await UpdateException(entity, exception, ct);
                }
                else
                {
                    exceptionId = await CreateException(entity, exception, ct);
                }

                await _context.SaveChangesAsync(ct);
                return exceptionId;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<long> UpdateException(ExceptionResquestDto entity, SmartqException? exception, CancellationToken ct)
        {
            var exceptionId = entity.Exception.Id;

            if (await IsOverlapped(entity))
            {
                return -1;
            }

            var existingExceptionItems = await _context.SmartqExceptionItems
                .Where(x => x.ExceptionId == exceptionId)
                .ToListAsync(ct);

            var existingMap = existingExceptionItems.ToDictionary(
                x => (x.ExceptionId, x.MealCategory),
                x => x
            );

            if (entity.ExceptionItems?.Any() == true)
            {
                foreach (var ent in entity.ExceptionItems)
                {
                    var key = (ent.ExceptionId, ent.MealCategory);

                    if (existingMap.TryGetValue(key, out var local))
                    {
                        // 🔄 Update existing record
                        local.MealTypeId = ent.MealTypeId;
                        local.SpecialInstructionIds = ent.SpecialInstructionIds;
                        local.Details = ent.Details;
                        local.Monday = ent.Monday;
                        local.Tuesday = ent.Tuesday;
                        local.Wednesday = ent.Wednesday;
                        local.Thursday = ent.Thursday;
                        local.Friday = ent.Friday;

                        _context.SmartqExceptionItems.Update(local);
                    }
                    else
                    {
                        // ➕ Insert new record
                        var newItem = new SmartqExceptionItem
                        {
                            Id = $"{ent.MealCategory}:{exceptionId}", // Ensure this ID format is valid
                            ClientId = ent.ClientId,
                            MealCategory = ent.MealCategory,
                            MealTypeId = ent.MealTypeId,
                            SpecialInstructionIds = ent.SpecialInstructionIds,
                            Details = ent.Details,
                            Monday = ent.Monday,
                            Tuesday = ent.Tuesday,
                            Wednesday = ent.Wednesday,
                            Thursday = ent.Thursday,
                            Friday = ent.Friday,
                            ExceptionId = exceptionId
                        };
                        await _context.SmartqExceptionItems.AddAsync(newItem, ct);
                        await _context.SaveChangesAsync(ct);
                    }
                }
            }

            exception = await _context.SmartqExceptions
            .FirstOrDefaultAsync(e => e.Id == entity.Exception.Id, ct);
            if (exception != null)
            {
                exception.StartDate = entity.Exception.StartDate;
                exception.EndDate = entity.Exception.EndDate;
                exception.Status = entity.Exception.Status;
                exception.UpdatedOn = DateTime.Today;
                _context.SmartqExceptions.Update(exception);
            }
            
            var client = _context.MowClients.FirstOrDefault(d => d.UserId == entity.Exception.ClientId);
            client!.ModifyDate = DateTime.Now;
            if (client != null)
            {
                _context.Update(client);
            }

            return exception.Id;
        }

        public async Task<bool> IsOverlapped(ExceptionResquestDto entity)
        {
            try
            {
                var exId = new MySqlParameter("@ex_id", entity.Exception.Id);
                var clientId = new MySqlParameter("@clientid", entity.Exception.ClientId);
                var fromDate = new MySqlParameter("@fromDate", entity.Exception.StartDate);
                var toDate = new MySqlParameter("@toDate", entity.Exception.EndDate);

                var results = await _context.Set<OverlapResult>()
                .FromSqlRaw(MealName.ExceptionOverlapping.GetDescription(), clientId, fromDate, toDate, exId)
                .AsNoTracking()
                .ToListAsync(); // ✅ Materialize first

                var result = results.FirstOrDefault(); // ✅ Now safe client-side operation

                return result?.isOverlapped ?? false;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public async Task<long> CreateException(ExceptionResquestDto entity, SmartqException? exception, CancellationToken ct)
        {
            if (await IsOverlapped(entity))
            {
                return -1;
            }
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
               
                // Create a new exception record
                var exceptions = new SmartqException
                {
                    ClientId = entity.Exception.ClientId,
                    StartDate = entity.Exception.StartDate!.Value.Date,
                    EndDate = entity.Exception.EndDate!.Value.Date,
                    Status = entity.Exception.Status,
                    UpdatedOn = entity.Exception.UpdatedOn,
                    UpdatedBy = entity.Exception.UpdatedBy
                };
                await _context.SmartqExceptions.AddAsync(exceptions, ct);
                await _context.SaveChangesAsync(ct);
                if (entity.ExceptionItems != null && entity.ExceptionItems.Count > 0)
                {
                    // Create a new exception record
                    var itemList = entity.ExceptionItems;
                    foreach (var item in itemList)
                    {
                        var newItem = new SmartqExceptionItem
                        {
                            Id = item.MealCategory + ":" + exceptions.Id,
                            ClientId = item.ClientId,
                            MealCategory = item.MealCategory,
                            MealTypeId = item.MealTypeId,
                            SpecialInstructionIds = item.SpecialInstructionIds,
                            Details = item.Details,
                            Monday = item.Monday,
                            Tuesday = item.Tuesday,
                            Wednesday = item.Wednesday,
                            Thursday = item.Thursday,
                            Friday = item.Friday,
                            Saturday = item.Saturday,
                            Sunday = item.Sunday,
                            ExceptionId = exceptions.Id
                        };
                        await _context.SmartqExceptionItems.AddAsync(newItem, ct);
                    }

                    await _context.SaveChangesAsync(ct);
                    
                }
                var client = _context.MowClients.FirstOrDefault(d => d.UserId == entity.Exception.ClientId);
                client!.ModifyDate = DateTime.Now;
                if (client != null)
                {
                    _context.Update(client);
                }
                return exceptions.Id;
            }
            catch (Exception ex)
            {
                _context.Remove(exception);
                await _context.SaveChangesAsync(ct);
                await transaction.RollbackAsync();
                throw new Exception("Error creating exception", ex);
            }
            finally
            {
                await transaction.CommitAsync();
            }

        }

        public async Task<IList<ExceptionResponseDto>> GetExceptionsByClientId(RequestIdDto clientId, CancellationToken ct)
        {
            var exceptionDetails = await _context.SmartqExceptions
                .Where(e => e.ClientId == clientId.Id)
                .Select(e => new ExceptionResponseDto
                {
                    StartDate= e.StartDate,
                    EndDate = e.EndDate,
                    Status = e.Status,
                    UpdatedOn = e.UpdatedOn,
                    UpdatedBy = e.UpdatedBy
                })
                .ToListAsync(ct);
            return exceptionDetails;
        }

        public async Task<ExceptionResquestDto> GetExceptionsById(RequestIdDto Id, CancellationToken ct)
        {
            ExceptionResquestDto resquestDto = new ExceptionResquestDto();
            try
            {
                if (Id == null)
                {
                    throw new ArgumentException("No exceptions data provided");
                }
                else
                {
                    var exceptionItems = await (from items in _context.SmartqExceptionItems
                                           join exceptions in _context.SmartqExceptions
                                           on items.ExceptionId equals exceptions.Id
                                           where exceptions.Id == Id.Id
                                           select new ExceptionItemDto
                                           {
                                                Id = items.Id,
                                                ClientId = items.ClientId,
                                                MealCategory = items.MealCategory,
                                                MealTypeId = items.MealTypeId,
                                                SpecialInstructionIds = items.SpecialInstructionIds,
                                                Details = items.Details,
                                                Monday = items.Monday,
                                                Tuesday = items.Tuesday,
                                                Wednesday = items.Wednesday,
                                                Thursday = items.Thursday,
                                                Friday = items.Friday,
                                                Saturday = items.Saturday,
                                                Sunday = items.Sunday,
                                                ExceptionId = items.ExceptionId
                                           }
                                    ).ToListAsync(ct);

                    var exception = from exceptions in _context.SmartqExceptions
                                    where exceptions.Id == Id.Id
                                    select new ExceptionResponseDto
                                    {
                                        Id = exceptions.Id,
                                        ClientId = exceptions.ClientId,
                                        StartDate = exceptions.StartDate,
                                        EndDate = exceptions.EndDate,
                                        Status = exceptions.Status,
                                        UpdatedOn = exceptions.UpdatedOn,
                                        UpdatedBy = exceptions.UpdatedBy
                                    };



                    if (exception == null)
                    {
                        throw new ArgumentException("Unable to Find Exception Data");
                    }
                    else
                    {
                        resquestDto.Exception = exception.FirstOrDefault();
                        resquestDto.ExceptionItems = exceptionItems;
                        return resquestDto;
                    }

                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<(IList<ExceptionResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, string? search,
                string? startDate, string? endDate, long clientId, CancellationToken ct)
        {
            DateTime? parsedStartDate = null;
            DateTime? parsedEndDate = null;

            if (!string.IsNullOrEmpty(startDate))
            {
                parsedStartDate = DateTime.ParseExact(startDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            if (!string.IsNullOrEmpty(endDate))
            {
                parsedEndDate = DateTime.ParseExact(endDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            var query = BuildTemplateSearchQuery(search, searchDto, parsedStartDate, parsedEndDate, clientId);
            var totalCount = await query.CountAsync(ct);
            var paginationInformation = new PaginationInformation(totalCount, paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }

        private IQueryable<ExceptionResponseDto> BuildTemplateSearchQuery(string? search, string? searchDto, DateTime? startDate, DateTime? endDate, long clientId)
        {
            List<long> exitReasonIds = new List<long> { 36, 37, 39 };
            IQueryable<ExceptionResponseDto> query;
            if (startDate.HasValue && endDate.HasValue)
            {
                //Start Date and End Date Has values
                query = from sq in _context.SmartqExceptions
                            join adm in _context.AdministrationAccounts
                            on sq.UpdatedBy equals adm.Id into admGroup
                            from adm in admGroup.DefaultIfEmpty() // left join
                            join cl in _context.MowClients
                            on sq.ClientId equals cl.UserId
                        where (
                 // If exit_reason_id is NULL: show current or future exceptions
                 (cl.ExitResaonId == null &&
                     (
                               sq.StartDate!.Value.Date >= startDate.Value.Date
                               && sq.EndDate!.Value.Date <= endDate
                     ))
                     ||
                 // If exit_reason_id is NOT NULL AND is in (36, 37, 39): show old exceptions that started on or before exit date
                 (cl.ExitResaonId != null &&
                  (
                               sq.StartDate!.Value.Date >= startDate.Value.Date
                               && sq.EndDate!.Value.Date <= endDate
                  )))
                   && sq.ClientId == clientId
                  select new ExceptionResponseDto
                  {
                      Id = sq.Id,
                      StartDate = sq.StartDate,
                      EndDate = sq.EndDate,
                      Status = sq.Status,
                      UpdatedOn = sq.UpdatedOn,
                      UpdatedBy = sq.UpdatedBy,
                      UpdatedByUser = adm.FullName
                  };
            }
            else
            {
                query = from sq in _context.SmartqExceptions
                            join adm in _context.AdministrationAccounts
                            on sq.UpdatedBy equals adm.Id into admGroup
                            from adm in admGroup.DefaultIfEmpty() // left join
                            join cl in _context.MowClients
                            on sq.ClientId equals cl.UserId
                        where (
                 // If exit_reason_id is NULL: show current or future exceptions
                 (cl.ExitResaonId == null &&
                     (
                         DateTime.Today >= sq.StartDate && DateTime.Today <= sq.EndDate
                         || (sq.StartDate >= DateTime.Today && sq.EndDate >= DateTime.Today)
                     )
                 )
                 ||
                 // If exit_reason_id is NOT NULL AND is in (36, 37, 39): show old exceptions that started on or before exit date
                 (cl.ExitResaonId != null && exitReasonIds.Contains(cl.ExitResaonId.Value) &&
                  sq.StartDate.Value.Date <= cl.ExitDate.Value.Date)
             )  && sq.ClientId == clientId
                        select new ExceptionResponseDto
                            {
                                Id = sq.Id,
                                StartDate = sq.StartDate,
                                EndDate = sq.EndDate,
                                Status = sq.Status,
                                UpdatedOn = sq.UpdatedOn,
                                UpdatedBy = sq.UpdatedBy,
                                UpdatedByUser = adm.FullName
                            };

            }

            return query;
        }
        public async Task<bool> DeleteExceptions(ExceptionDeleteDto entity, CancellationToken ct)
        {
            try
            {
                var exceptionItem = await _context.SmartqExceptionItems.Where(x => x.ExceptionId == entity.RequestId).ToListAsync();
                var exception = await _context.SmartqExceptions.Where(x => x.Id == entity.RequestId).FirstOrDefaultAsync();
                if (exceptionItem != null && exception != null)
                {
                    _context.SmartqExceptionItems.RemoveRange(exceptionItem);
                    _context.Remove(exception);
                    var client = _context.MowClients.FirstOrDefault(d => d.UserId == entity.ClientId);
                    client!.ModifyDate = DateTime.Now;
                    if(client != null)
                    {
                        _context.Update(client);
                    }
                    await _context.SaveChangesAsync(ct);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
               
                return false;
            }
        }
        public async Task<KitchenRouteDto> GetKitchenRoute(RequestIdDto id, CancellationToken ct)
        {
            var record = await (from t1 in _context.MowClients
             join t2 in _context.MowClientKitchens on t1.Id equals t2.MowClientId
             join t3 in _context.MowKitchens on t2.MowKitchenId equals t3.Id
             join t4 in _context.MowClientRoutes on t1.Id equals t4.MowClientId
             join t5 in _context.MowRoutes on t4.MowRoutesId equals t5.Id
             where t1.UserId == id.Id
             select new KitchenRouteDto
             {
                 RouteName = t5.RouteName,
                 KitchenName = t3.KitName,
                 CutOffTime = t3.CutoffTime.ToString()
             }).FirstOrDefaultAsync(ct);

            return record;

        }
    }
}
