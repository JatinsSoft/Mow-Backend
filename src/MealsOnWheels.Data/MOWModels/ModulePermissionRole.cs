

using MealsOnWheels.Data.MowModels;

namespace MealsOnWheels.Data.MOWModels
{
    public class ModulePermissionRole
    {
        public int Id { get; set; }
        public int ModulePermissionId { get; set; }
        public ModulePermission ModulePermission { get; set; } = null!;
        public long RoleId { get; set; }
        public SystemUserrole Role { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }

}
