using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.Request.Client;


namespace MealsOnWheels.Data.IRepository.Client
{
    public interface IClientRepository : IMowRepository<MowClient>
    {
        Task<List<MowClient>> GetClientList(Models.Master.CustomData? customData, CancellationToken ct);

        public Task<(IList<ClientDetailsResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string? search, CancellationToken ct);

        // add or edit Client record and Additional Info 
        Task<long> CreateOrUpdateClient(ClientDetailRequestDto entity, CancellationToken ct);
        Task<long> CreateOrUpdateMealDetails(ClientMealDetailsDto entity, CancellationToken ct);
        Task<ClientMealDetailsDto> GetMealDetailsByClientId(RequestIdDto clientId, CancellationToken ct);
        Task<(IList<MealHistoryResponseDto>, PaginationInformation pageInfo)> GetMealHistoryRecordsByClientId(PaginationRequest paginationRequestDto, string searchDto, bool isActive,
                        string? search, string? craetedDate, string? endDate, long craetedBy, CancellationToken ct);
        Task<bool> AddFeedback(MealHistorySmartqFeedbackDto feedback, CancellationToken ct);
        Task<bool> DeleteFeedback(RequestOrderIdDto deleteOrderI, CancellationToken ct); // Add this line
        Task<ClientDetailsResponseDto> GetById(RequestIdDto dto, CancellationToken ct);

        Task<List<MealInfoDto>> GetMealInfo(MealInfoRequestDto id, CancellationToken ct);
        Task<List<MowKitchen>> GetKitchenByDhbId(long kitchenId, CancellationToken ct);
        Task<List<MowRoute>> GetRoutesByKitchenId(long kitchenId, CancellationToken ct);
        Task<List<MowClient>> GetClientsByRouteId(long routeID, CancellationToken ct);
        Task<List<EmergencyRelationshipDto>> GetEmergencyRelationship(CancellationToken ct);
<<<<<<< HEAD
        Task<bool> AddCreditMealAsync(MealHistoryCreditMealDto request, CancellationToken ct);
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
    }
}

