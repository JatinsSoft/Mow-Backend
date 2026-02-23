using MealsOnWheels.Shared.DTO.Abstractions;
using MealsOnWheels.Shared.OperationResult;
namespace MealsOnWheels.Business.IBusinessServices.CronJob
{
    public interface ICronJobServices
    {
        Task<ServiceOperationResult<int>> AddOrderDetails(List<KitchenMatch> kitchenMatch , CancellationToken ct);
    }
}
