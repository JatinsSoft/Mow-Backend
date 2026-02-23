
namespace MealsOnWheels.Shared.DTO.Abstractions
{
    public class KitchenMatch
    {
        public long KitchenId { get; set; }
        public int MatchType { get; set; } // 0 = Cutoff, 1 = Forecast, 2 = Both
    }

}
