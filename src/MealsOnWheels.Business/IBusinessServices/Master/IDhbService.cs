using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;


namespace MealsOnWheels.Business.IBusinessServices.Master
{
    public interface IDhbService
    {
        Task<ServiceOperationResult<List<MowDhb>>> GetDataAsync(CancellationToken ct);

        Task<ServiceOperationResult<long>> CreateOrUpdateDhb(DhbRequestDto entity, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeleteDhb(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationResult<DhbResponseDto>> DhbDetailById(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<DhbResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeactivateDhb(long id, CancellationToken ct); // Add this line
        // New method to get the maximum DhbId
        Task<ServiceOperationResult<long>> GetMaxDhbIdAsync(CancellationToken ct);

    }
}
