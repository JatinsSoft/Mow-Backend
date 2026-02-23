namespace MealsOnWheels.Shared.DTO.Client
{
    public class MealHistorySmartqFeedbackDto
    {
        public string OrderId { get; set; } = null!;
        public long ClientId { get; set; }
        public string FeedbackDetails { get; set; } = null!;
        public string FeedbackType { get; set; } = null!;
        public string CustomType { get; set; } = null!;
        public long UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; } = DateTime.Now;
    }
}
