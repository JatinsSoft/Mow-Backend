
namespace MealsOnWheels.Data.MOWModels
{
    public class ModulePermission
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public Module Module { get; set; } = null!;
        public int PermissionId { get; set; }
        public Permission Permission { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public ICollection<ModulePermissionRole> ModulePermissionRoles { get; set; } = new List<ModulePermissionRole>();
    }

}
