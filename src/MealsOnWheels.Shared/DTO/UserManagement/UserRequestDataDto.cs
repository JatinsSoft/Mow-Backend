using MealsOnWheels.Shared.DTO.Abstractions;

namespace MealsOnWheels.Shared.DTO.UserManagement
{
    public class UserRequestDataDto : UserDataDto
    {
        public List<int> RoleIds { get; set; } = [];
    }
}