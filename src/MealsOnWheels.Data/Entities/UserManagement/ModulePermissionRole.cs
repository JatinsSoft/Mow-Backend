namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class ModulePermissionRoles
    {
        public int RoleId { get; set; }
        public Role Role { get; set; } = null!; //Navigation property
        public int ModulePermissionsId { get; set; }
        public ModulePermission ModulePermission { get; set; } = null!; //Navigation property
    }
}