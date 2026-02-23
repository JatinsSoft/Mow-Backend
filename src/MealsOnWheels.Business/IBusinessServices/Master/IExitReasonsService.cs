using MealsOnWheels.Shared.DTO.MainData;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.OperationResult;
using MealsOnWheels.Shared.DTO.Pagination;
namespace MealsOnWheels.Business.IBusinessServices.Master
{
    public interface IExitReasonsService
    {
        Task<ServiceOperationResult<List<ExitReasonsDto>>> GetAllExitReasons(CancellationToken ct);
        Task<ServiceOperationResult<List<ExitReasonsDto>>> GetExitReasonsById(CustomDataDto? customDataDto, CancellationToken ct);
        Task<ServiceOperationResult<int>> SaveExitReasons(ExitReasonsDto exitReasonsDto, CancellationToken ct);
        Task<ServiceOperationResult<int>> UpdateExitReasons(ExitReasonsDto exitReasonsDto, CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<ExitReasonsDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeactivateExitReason(long id, CancellationToken ct);
    }
}
