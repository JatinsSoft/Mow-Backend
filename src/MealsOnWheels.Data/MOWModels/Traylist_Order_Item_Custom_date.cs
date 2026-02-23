namespace MealsOnWheels.Data.MowModels;

public partial class Traylist_Order_Item_Custom_date
{
    public string OrderItemId { get; set; } = null!;

    public string OrderId { get; set; } = null!;

    public long? ClientId { get; set; }

    public long? RouteId { get; set; }

    public long? DhbId { get; set; }

    public long? KitId { get; set; }

    public string? MealCategory { get; set; }

    public long? MealTypeId { get; set; }

    public long? DriverAssocId { get; set; }

    public string? SpecialInstructionIds { get; set; }

    public string? Details { get; set; }

    public int? Quantity { get; set; }

    public float? RecipeAmount { get; set; }

    public float? SubsidyAmount { get; set; }

    public DateTime? TimeStamp { get; set; }

    public string? OrderDate { get; set; }
}
