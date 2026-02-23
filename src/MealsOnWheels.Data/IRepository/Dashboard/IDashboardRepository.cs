using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Data.MOWModels;
namespace MealsOnWheels.Data.IRepository.Dashboard
{
    public interface IDashboardRepository: IMowRepository<ClientSummary>
    {
        Task<ClientSummary> GetClientSummaryDetails(CancellationToken ct);
        Task<List<MowClient>> GetNewClients(CancellationToken ct);
        Task<MealSummary> GetMealSummaryByKitchen(long id, CancellationToken ct);
    }
}