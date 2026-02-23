using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.MowModels;
namespace MealsOnWheels.Data.IRepository.CronJob
{
    public interface ICronJobRepository : IMowRepository<MowKitchen>
    {
        Task<int> AddNewOrderDetails(List<long> id, CancellationToken ct);
        Task<int> AddForecastOrderDetails(List<long> id, CancellationToken ct);
    }
}
