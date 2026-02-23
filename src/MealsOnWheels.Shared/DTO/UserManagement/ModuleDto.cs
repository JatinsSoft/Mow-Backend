using MealsOnWheels.Shared.DTO.Abstractions;

namespace MealsOnWheels.Shared.DTO.UserManagement
{
    public class ModuleDto : BaseDataDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public ICollection<PermissionDto> Permissions { get; set; } = null!;
    }
}