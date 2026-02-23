using MealsOnWheels.Shared.DTO.Abstractions;

namespace MealsOnWheels.Shared.DTO.UserManagement
{
    public class PermissionDataDto : BaseDataDto
    {
        public string Name { get; set; } = null!;
        public int ModulePermissionId { get; set; } = 0!;
        public bool IsPermissionSelected { get; set; } = false!;
    }
}