using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.Master
{
    public class Evidence : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Type { get; set; } = null!;

        public int SubControlId { get; set; } // Foreign key
        public SubControl SubControl { get; set; } = null!; // Navigation property
    }
}
