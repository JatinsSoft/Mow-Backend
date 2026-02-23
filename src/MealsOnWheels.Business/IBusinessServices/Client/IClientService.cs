using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.Request.Client;
using MealsOnWheels.Shared.OperationResult;


namespace MealsOnWheels.Business.IBusinessServices.Client
{
    public interface IClientService
    {
        Task<ServiceOperationResult<List<ClientDetailsResponseDto>>> GetDataAsync(CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<ClientDetailsResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<long>> CreateOrUpdateClient(ClientDetailRequestDto entity, CancellationToken ct);
        Task<ServiceOperationResult<ClientDetailsResponseDto>> ClientBaseDetailById(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationResult<long>> AddClientMealInfo(ClientMealDetailsDto clientInfo, CancellationToken ct);
        Task<ServiceOperationResult<ClientMealDetailsDto>> GetMealDetailsByClientId(RequestIdDto clientId, CancellationToken ct);

        Task<ServiceOperationPaginatedResult<IList<MealHistoryResponseDto>, PaginationInformationDto>> GetMealHistoryRecordsByClientId(SearchPaginationRequestDto request, CancellationToken ct);
        Task<ServiceOperationResult<bool>> AddFeedback(MealHistorySmartqFeedbackDto feedback, CancellationToken ct);

        Task<ServiceOperationResult<bool>> DeleteFeedback(RequestOrderIdDto deleteOrderId, CancellationToken ct);
        Task<ServiceOperationResult<List<MealInfoDto>>> GetMealInfo(MealInfoRequestDto id,CancellationToken ct);
        Task<ServiceOperationResult<List<MowKitchen>>> GetKitchenByDhbId(long id, CancellationToken ct);
        Task<ServiceOperationResult<List<MowRoute>>> GetRoutesByKitchenId(long kitchenId, CancellationToken ct);
        Task<ServiceOperationResult<List<MowClient>>> GetClientsByRouteId(long routeID, CancellationToken ct);

        Task<ServiceOperationResult<byte[]?>> LabelList(MealInfoRequestDto listRequest, CancellationToken ct);
        Task<ServiceOperationResult<List<EmergencyRelationshipDto>>> GetEmergencyRelationship(CancellationToken ct);
<<<<<<< HEAD
        Task<ServiceOperationResult<bool>> AddCreditMeal(MealHistoryCreditMealDto request, CancellationToken ct);
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
    }
}
