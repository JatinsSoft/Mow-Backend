using MealsOnWheels.Shared.DTO.Abstractions;

namespace MealsOnWheels.Shared.DTO.UserManagement
{
    public class PermissionDto : BaseDataDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}