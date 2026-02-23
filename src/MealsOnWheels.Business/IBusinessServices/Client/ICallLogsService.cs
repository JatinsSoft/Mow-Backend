using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;


namespace MealsOnWheels.Business.IBusinessServices.Client
{
    public interface ICallLogsService
    {

        Task<ServiceOperationResult<long>> AddCallLog(CallLogRequestDto callLog, CancellationToken ct);
        Task<ServiceOperationResult<List<CallLogDto>>> GetCallLogsByClientId(RequestIdDto idDto, CancellationToken ct);

        Task<ServiceOperationPaginatedResult<IList<CallLogDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeleteCallLog(DeleteCallLogDto id, CancellationToken ct);

    }
}
