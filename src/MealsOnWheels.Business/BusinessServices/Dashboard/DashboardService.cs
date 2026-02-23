using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Dashboard;
using MealsOnWheels.Data.IRepository.Dashboard;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.Dashboard;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;
namespace MealsOnWheels.Business.BusinessServices.Dashboard
{
    public class DashboardService(IDashboardRepository dashboardRepository, IMapper mapper) : IDashboardService
    {
        public async Task<ServiceOperationResult<ClientSummaryDto>> GetClientSummary(CancellationToken ct)
        {
            var clientSummary = await dashboardRepository.GetClientSummaryDetails(ct);
            if (clientSummary != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<ClientSummaryDto>(clientSummary), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<ClientSummaryDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }
        public async Task<ServiceOperationResult<List<ClientDetailsResponseDto>>> GetRecentClients(CancellationToken ct)
        {
            var clientList = await dashboardRepository.GetNewClients(ct);
            if (clientList != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<ClientDetailsResponseDto>>(clientList), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<List<ClientDetailsResponseDto>>(ResponseMessagesList.NoRecordFound.GetDescription());
        }
        public async Task<ServiceOperationResult<MealSummaryDto>> GetMealSummary(long id, CancellationToken ct)
        {
            var mealSummary = await dashboardRepository.GetMealSummaryByKitchen(id, ct);
            if (mealSummary != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<MealSummaryDto   >(mealSummary), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<MealSummaryDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }
    }
}
