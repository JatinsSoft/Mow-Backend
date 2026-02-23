using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;


namespace MealsOnWheels.Business.IBusinessServices.Master
{

    public interface IRoutesService
    {
        Task<ServiceOperationResult<List<RoutesResponseDto>>> GetDataAsync(CancellationToken ct);
        Task<ServiceOperationResult<long>> CreateOrUpdateRoute(RoutesDto entity, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeleteRoute(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationResult<RoutesResponseDto>> RouteDetailById(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<RoutesResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);

        Task<ServiceOperationResult<bool>> DeactivateRoute(long id, CancellationToken ct);

    }
}
