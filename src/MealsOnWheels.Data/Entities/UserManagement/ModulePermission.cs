using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class ModulePermission : BaseEntity
    {
        public Module Module { get; set; } = null!; //Navigation property        
        public Permission Permission { get; set; } = null!; //Navigation property
        public ICollection<Role> Roles { get; set; } = new List<Role>(); // Navigation property
    }
}