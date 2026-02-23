using MealsOnWheels.Data.Entities.Abstractions;
namespace MealsOnWheels.Data.Entities.Master
{
    public class Domain : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}
