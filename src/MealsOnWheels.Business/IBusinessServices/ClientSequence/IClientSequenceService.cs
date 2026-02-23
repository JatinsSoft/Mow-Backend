using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;
namespace MealsOnWheels.Business.IBusinessServices.ClientSequence
{
    public interface IClientSequenceService
    {
        Task<ServiceOperationResult<List<MowClient>>> GetDataAsync(CancellationToken ct);

        Task<ServiceOperationResult<long>> UpdateClientSequence(ClientSequenceRequestDto entity, CancellationToken ct);
        Task<ServiceOperationResult<ClientSequenceResponseDto>> ClientSequenceDetailById(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<ClientSequenceResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<List<MowRoute>>> GetRoutesByKitchenId(long id ,CancellationToken ct);
        Task<ServiceOperationResult<List<MowClient>>> GetClientsByRouteId(long routeID, CancellationToken ct);

    }
}
