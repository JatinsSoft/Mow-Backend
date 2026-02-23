namespace MealsOnWheels.Shared.DTO.Client
{
    public class MealSubscriptionDto
    {
        public long ClientId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public long? ExitReasonId { get; set; }

    }
}
