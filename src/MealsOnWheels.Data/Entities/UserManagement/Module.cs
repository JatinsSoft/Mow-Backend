using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class Module : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DisplaySequence { get; set; }
        public ICollection<Permission> Permissions { get; set; } = new List<Permission>();
    }
}