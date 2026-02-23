using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;

namespace MealsOnWheels.Business.IBusinessServices.Master
{
    public interface IReferrerService
    {
        Task<ServiceOperationResult<long>> CreateOrUpdateReferrer(ReferrerDto entity, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeleteReferrer(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationResult<List<ReferrerResponseDto>>> GetDataAsync(CancellationToken ct);
        Task<ServiceOperationResult<ReferrerResponseDto>> ReferrerDetailById(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeactivateReferrer(long id, CancellationToken ct); // Add this line
        Task<ServiceOperationResult<List<ReferrerResponseDto>>> GetAllReferrersByStatus(string isActive, CancellationToken ct); // Add this line
        Task<ServiceOperationPaginatedResult<IList<ReferrerResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<long>> GetMaxReferralIdAsync(CancellationToken ct);


    }
}
