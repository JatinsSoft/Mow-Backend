using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using Microsoft.EntityFrameworkCore;
using static MealsOnWheels.Data.RequestEnum.RequestEnum;
namespace MealsOnWheels.Data.Repository.Master
{
    public class ExitReasonsRepository : MowRepository<MowExitReason>, IExitReasonsRepository
    {
        private readonly MowContext _context;
        public ExitReasonsRepository(MowContext dbContext) : base(dbContext) => _context = dbContext;
        public async Task<List<MowExitReason>> GetReasonWiseDetail(Models.Master.CustomData? customData, CancellationToken ct)
        {
            var exitReason = await _context.MowExitReasons
                .Where(c => c.Id == customData!.Id)
                .Select(c => new MowExitReason
                {
                    Id = c.Id,
                    ExitReasonId = c.ExitReasonId,
                    ExitReason = c.ExitReason,
                    Status = c.Status,
                    CreatedDate = c.CreatedDate,
                    ChangedDate = c.ChangedDate,
                    SystemOwner = c.SystemOwner,
                    SystemChangedBy = c.SystemChangedBy,
                }).ToListAsync(ct);
            return exitReason;
        }
        public async Task<int> UpdateExitReasonsList(MowExitReason entity, CancellationToken ct)
        {
            var template = await GetFirstOrDefault(m => m.Id == entity.Id, ct);
            _context.Entry(template).OriginalValues.SetValues(template);
            _context.Entry(template).CurrentValues.SetValues(entity);
            return await Update(entity, ct);
        }
        public async Task<(IList<MowExitReason>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto,bool isActive,CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(isActive);
            var totalRecords = await query.CountAsync(ct);
            var paginationInformation = new PaginationInformation(totalRecords, paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }
        public async Task<bool> DeactivateExitReason(long id, CancellationToken ct)
        {
            var exitReason = await _context.MowExitReasons.FindAsync([id], ct);
            if (exitReason != null)
            {
                exitReason.Status = StatusType.InActiveStatus.GetDescription();
                _context.Update(exitReason);
                await _context.SaveChangesAsync(ct);
                return true;
            }
            return false;
        }
        private IQueryable<MowExitReason> BuildTemplateSearchQuery(bool isActive)
        {
            var query = from reason in _context.MowExitReasons
                        orderby reason.ExitReason ascending
                        select new MowExitReason
                        {
                            Id = reason.Id,
                            ExitReasonId = reason.ExitReasonId,
                            ExitReason = reason.ExitReason,
                            Status = reason.Status,
                            CreatedDate = reason.CreatedDate,
                            ChangedDate = reason.ChangedDate,
                            SystemOwner = reason.SystemOwner,
                            SystemChangedBy = reason.SystemChangedBy,
                        };
            if (isActive)
            {
                query = query.Where(u => u.Status!.Equals(StatusType.ActiveStatus.GetDescription()));
            }
            return query;
        }
    }
}
