namespace MealsOnWheels.Data.MowModels;

public partial class MowMealType
{
    public long Id { get; set; }

    public long? MealId { get; set; }

    public string? MealName { get; set; }

    public string? MealCategory { get; set; }

    public bool? IsSpl { get; set; }

    public string? ShortName { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ChangedDate { get; set; }

    public long? SystemOwner { get; set; }

    public long? SystemChangedBy { get; set; }
}
