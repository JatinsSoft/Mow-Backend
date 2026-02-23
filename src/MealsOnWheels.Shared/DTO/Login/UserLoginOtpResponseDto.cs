using MealsOnWheels.Shared.DTO.UserManagement;

namespace MealsOnWheels.Shared.DTO.Login
{
    public class UserLoginOtpResponseDto : UserEmailRequestDto
    {
        public string LoginOtp { get; set; } = null!;
        public string LoginToken { get; set; } = null!;
        public UserResponseDataDto UserData { get; set; } = null!;
    }
}