using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;

namespace MealsOnWheels.Business.IBusinessServices.Master.Ethnicity
{
    public interface IEthnicityService
    {
        Task<ServiceOperationResult<List<MowEthnicity>>> GetDataAsync(CancellationToken ct);
        Task<ServiceOperationResult<long>> CreateOrUpdateEthnicity(EthnicityRequestDataDto entity, CancellationToken ct);
        Task<ServiceOperationResult<EthnicityResponseDataDto>> EthnicityDetailById(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<EthnicityResponseDataDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeleteEthnicity(long id, CancellationToken ct);

    }
}
