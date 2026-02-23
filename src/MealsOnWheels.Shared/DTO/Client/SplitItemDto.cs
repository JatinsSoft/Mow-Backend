namespace MealsOnWheels.Shared.DTO.Client
{
    public class SplitItemDto
    {
        public string OrderId { get; set; }
        public string OrderItemId { get; set; }
        public int? Quantity { get; set; }
        public string? SpecialInstructionIds { get; set; }
        public long? MealTypeId { get; set; }
        public long? ClientId { get; set; }
        public string? OrderDate { get; set; }
        public string SplitValue { get; set; }
        public string Details { get; set; } = string.Empty;
        public string MealCategory { get; set; } = string.Empty;
    }
}
