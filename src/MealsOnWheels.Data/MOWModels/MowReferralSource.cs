namespace MealsOnWheels.Data.MowModels;

public partial class MowReferralSource
{
    public long Id { get; set; }

    public long? ReferrerId { get; set; }

    public string? ReferrerName { get; set; }

    public string? Status { get; set; }

    public DateTime  CreatedDate { get; set; }

    public DateTime? ChangedDate { get; set; }

    public long SystemOwner { get; set; }

    public long? SystemChangedBy { get; set; }
}
