namespace MealsOnWheels.Shared.DTO.Client
{
    public class MealSubscriptionItemDto
    {
        public long? ClientId { get; set; }
        public string? MealCategory { get; set; }
        public long? MealTypeId { get; set; }
        public string? SpecialInstructionIds { get; set; }
        public string? Details { get; set; }
        public int? Monday { get; set; }
        public int? Tuesday { get; set; }
        public int? Wednesday { get; set; }
        public int? Thursday { get; set; }
        public int? Friday { get; set; }
        public int? Saturday { get; set; }
        public int? Sunday { get; set; }
        public string CustomId { get; set; } = null!;
    }
}
