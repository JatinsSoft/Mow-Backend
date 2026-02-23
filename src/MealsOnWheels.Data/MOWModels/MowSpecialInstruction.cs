namespace MealsOnWheels.Data.MowModels;

public partial class MowSpecialInstruction
{
    public long Id { get; set; }

    public long? SplInstId { get; set; }

    public string? SplInstName { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ChangedDate { get; set; }

    public long? SystemOwner { get; set; }

    public long? SystemChangedby { get; set; }
}
