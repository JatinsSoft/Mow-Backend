using MealsOnWheels.Shared.DTO.Abstractions;

namespace MealsOnWheels.Shared.DTO.UserManagement
{
    public class RoleDto : BaseDataDto
    {
        public long RoleId { get; set; }
        public string Name { get; set; } = null!;
        
    }
}