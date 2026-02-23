
using MealsOnWheels.Shared.DTO.Client;

namespace MealsOnWheels.Shared.DTO.MasterData
{
    // meal details dto info
    public class ClientMealDetailsDto
    {
        public List<MealSubscriptionItemDto>? MealSubscriptionItems { get; set; }
        public MealSubscriptionDto? MealSubscription { get; set; }
    }
    
    
}
