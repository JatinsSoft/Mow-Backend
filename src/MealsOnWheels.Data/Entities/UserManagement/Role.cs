using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class Role : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public ICollection<User> Users { get; set; } = new List<User>(); //Navigation property 
        public ICollection<ModulePermission> ModulePermissions { get; set; } = new List<ModulePermission>(); // Navigation property
    }
}