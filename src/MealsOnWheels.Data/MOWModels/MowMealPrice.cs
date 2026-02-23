using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MealsOnWheels.Data.MowModels;

public partial class MowMealPrice
{
    public long Id { get; set; }

    public string? MealCategory { get; set; }

    public decimal? SubsidyAmount { get; set; }

    public decimal? RecipeAmount { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? ChangedDate { get; set; }

    public long? SystemChangedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public long? SystemOwner { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
