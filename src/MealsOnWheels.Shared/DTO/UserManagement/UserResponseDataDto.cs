using MealsOnWheels.Shared.DTO.Abstractions;

namespace MealsOnWheels.Shared.DTO.UserManagement
{
    public class UserResponseDataDto : UserDataDto
    {
        public long UserId { get; set; }
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public ICollection<RoleDto> Roles { get; set; } = null!;
    }
}