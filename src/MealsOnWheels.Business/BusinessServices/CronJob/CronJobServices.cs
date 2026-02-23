using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.CronJob;
using MealsOnWheels.Data.IRepository.CronJob;
using MealsOnWheels.Shared.DTO.Abstractions;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;
namespace MealsOnWheels.Business.BusinessServices.CronJob
{
    public class CronJobServices(ICronJobRepository cronJobRepository) : ICronJobServices
    {
        public async Task<ServiceOperationResult<int>> AddOrderDetails(List<KitchenMatch> kitchenMatch ,CancellationToken ct)
        {
            var orderId = new List<long>();
            var forecastId = new List<long>();
            foreach (var kitchen in kitchenMatch)
            {
                if (kitchen.MatchType == 0)
                {
                    orderId.Add(kitchen.KitchenId);
                }
                else if (kitchen.MatchType == 1)
                {
                    forecastId.Add(kitchen.KitchenId);
                }
                else
                {
                    orderId.Add(kitchen.KitchenId);
                    forecastId.Add(kitchen.KitchenId);
                }
            }
            var result = await cronJobRepository.AddNewOrderDetails(orderId, ct);
            var forecastResult= await cronJobRepository.AddForecastOrderDetails(forecastId, ct);
            if (result > 0 || forecastResult>0)
            {
                return ServiceOperationResult.CreateWithSuccess(result, ResponseMessagesList.OrderDetailsAdded.GetDescription());
            }
            else
            {
                return ServiceOperationResult.CreateWithFailure<int>(ResponseMessagesList.OrderDetailsFailed.GetDescription());
            }
        }
    }
}
