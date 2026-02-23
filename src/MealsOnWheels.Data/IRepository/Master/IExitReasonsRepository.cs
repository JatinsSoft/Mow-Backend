using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Shared.OperationResult;
using MealsOnWheels.Data.IRepository.UserManagement;
namespace MealsOnWheels.Data.IRepository.Master
{
    public interface IExitReasonsRepository:IMowRepository<MowExitReason>
    {
        Task<List<MowExitReason>> GetReasonWiseDetail(Models.Master.CustomData? customData, CancellationToken ct);
        Task<int> UpdateExitReasonsList(MowExitReason entity, CancellationToken ct);
        Task<(IList<MowExitReason>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, bool isActive, CancellationToken ct);
        Task<bool> DeactivateExitReason(long id, CancellationToken ct);
    }
}
