namespace MealsOnWheels.Data.MowModels;

public partial class SmartqFeedback
{
    public string OrderId { get; set; } = null!;

    public long? ClientId { get; set; }

    public string? FeedbackDetails { get; set; }

    public string? FeedbackType { get; set; }

    public string? CustomType { get; set; }

    public long? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
