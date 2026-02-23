namespace MealsOnWheels.Shared.DTO.Login
{
    public class UserLoginDto : UserEmailRequestDto
    {
        public string Password { get; set; } = null!;
    }
}