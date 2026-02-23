namespace MealsOnWheels.Data.MowModels;

public partial class MowCity
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ChangedDate { get; set; }

    public long? SystemOwner { get; set; }

    public long? SystemChangedBy { get; set; }
}
