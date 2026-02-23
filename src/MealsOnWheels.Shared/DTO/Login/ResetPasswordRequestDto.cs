namespace MealsOnWheels.Shared.DTO.Login
{
    public class ResetPasswordRequestDto
    {
        public string EmailId { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string ConfMealsOnWheelsPassword { get; set; } = null!;
    }
}