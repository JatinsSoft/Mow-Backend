using MealsOnWheels.Shared.DTO.Client.Exception;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;


namespace MealsOnWheels.Business.IBusinessServices.Client
{
    public interface IExceptionService
    {
        Task<ServiceOperationResult<IList<ExceptionResponseDto>>> GetExceptionsByClientId(RequestIdDto clientId, CancellationToken ct);
        Task<ServiceOperationResult<ExceptionResquestDto>> GetExceptionsById(RequestIdDto Id, CancellationToken ct);
        Task<ServiceOperationResult<long>> CreateOrUpdateException(ExceptionResquestDto entity, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeleteException(ExceptionDeleteDto entity, CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<ExceptionResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<KitchenRouteDto>> GetKitchenRoute(RequestIdDto id, CancellationToken ct);
    }
}
