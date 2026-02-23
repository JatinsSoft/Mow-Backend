using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.Dashboard;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.OperationResult;
namespace MealsOnWheels.Business.IBusinessServices.Dashboard
{
    public interface IDashboardService
    {
        Task<ServiceOperationResult<ClientSummaryDto>> GetClientSummary(CancellationToken ct);
        Task<ServiceOperationResult<List<ClientDetailsResponseDto>>> GetRecentClients(CancellationToken ct);
        Task<ServiceOperationResult<MealSummaryDto>> GetMealSummary(long id, CancellationToken ct);
    }
}