namespace MealsOnWheels.Data.MowModels;

public partial class SmartqForecastOrder
{
    public string OrderId { get; set; } = null!;

    public long? ClientId { get; set; }

    public long? RouteId { get; set; }

    public long? DhbId { get; set; }

    public long? KitId { get; set; }

    public long? DriverAssocId { get; set; }

    public float? DeliveryPrice { get; set; }

    public float? TotalItemCost { get; set; }

    public DateTime? TimeStamp { get; set; }

    public string? OrderDate { get; set; }
}
