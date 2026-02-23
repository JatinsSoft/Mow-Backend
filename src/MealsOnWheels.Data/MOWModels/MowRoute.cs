namespace MealsOnWheels.Data.MowModels;

public partial class MowRoute
{
    public long Id { get; set; }

    public long? RouteId { get; set; }

    public string? RouteName { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ChangedDate { get; set; }

    public long? SystemChangedBy { get; set; }

    public long SystemOwner { get; set; }
}
