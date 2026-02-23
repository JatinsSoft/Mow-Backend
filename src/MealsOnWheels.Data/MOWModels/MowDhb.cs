namespace MealsOnWheels.Data.MowModels;

public partial class MowDhb
{
    public long Id { get; set; }

    public long? DhbId { get; set; } = 0;

    public string? DhbName { get; set; }

    public string? EmailId { get; set; }

    public string? PrimaryCno { get; set; }

    public string? AlternateCno { get; set; }

    public string? Address { get; set; }

    public string? ZipCode { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ChangedDate { get; set; }

    public long? SystemChangedBy { get; set; }

    public long? SystemOwner { get; set; }

    public bool? City2 { get; set; }
}
