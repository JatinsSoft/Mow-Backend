using MealsOnWheels.Shared.DTO.Abstractions;

namespace MealsOnWheels.Shared.DTO.UserManagement
{
    public class RoleModulePermissionDto : BaseDataDto
    {
        public string Name { get; set; } = null!;
        public ICollection<ModuleDataDto> Modules { get; set; } = null!;
    }
}