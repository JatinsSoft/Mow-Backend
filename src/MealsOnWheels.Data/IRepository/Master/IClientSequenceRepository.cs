using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;

namespace MealsOnWheels.Data.IRepository.Master
{
    public interface IClientSequenceRepository : IMowRepository<MowClient>
    {
        Task<long> UpdateClientSequence(ClientSequenceRequestDto entity, CancellationToken ct);
        Task<(IList<ClientSequenceResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct);

        Task<ClientSequenceResponseDto> GetById(RequestIdDto dto, CancellationToken ct);
        Task<List<MowRoute>> GetRoutesByKitchenId(long kitchenId, CancellationToken ct);
        Task<List<MowClient>> GetClientsByRouteId(long routeID, CancellationToken ct);

    }
}
