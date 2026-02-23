
namespace MealsOnWheels.Data.MowModels;

public partial class MowEthnicity
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ChangedDate { get; set; }

    public long? SystemOwner { get; set; }

    public long? SystemChangedBy { get; set; }
}
