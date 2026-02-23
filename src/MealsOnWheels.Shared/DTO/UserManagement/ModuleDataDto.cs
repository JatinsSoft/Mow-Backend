using MealsOnWheels.Shared.DTO.Abstractions;

namespace MealsOnWheels.Shared.DTO.UserManagement
{
    public class ModuleDataDto : BaseDataDto
    {
        public string Name { get; set; } = null!;
        public ICollection<PermissionDataDto> Permissions { get; set; } = null!;
    }
}