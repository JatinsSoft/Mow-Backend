using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;
namespace MealsOnWheels.Business.IBusinessServices.Master
{
    public interface ICityService
    {
        Task<ServiceOperationResult<List<MowCity>>> GetDataAsync(CancellationToken ct);
        Task<ServiceOperationResult<long>> CreateOrUpdateCity(CityRequestDto entity, CancellationToken ct);
        Task<ServiceOperationResult<CityResponseDto>> CityDetailById(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<CityResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeleteCity(long id, CancellationToken ct);
    }
}
