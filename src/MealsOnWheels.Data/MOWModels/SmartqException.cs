namespace MealsOnWheels.Data.MowModels;

public partial class SmartqException
{
    public long Id { get; set; }

    public long ClientId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Status { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public long? UpdatedBy { get; set; }
}
