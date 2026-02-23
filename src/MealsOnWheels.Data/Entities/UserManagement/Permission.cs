using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class Permission : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DisplaySequence { get; set; }
        public ICollection<Module> Modules { get; set; } = new List<Module>();
    }
}