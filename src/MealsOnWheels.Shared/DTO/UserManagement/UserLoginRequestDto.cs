using System.ComponentModel.DataAnnotations;


namespace MealsOnWheels.Shared.DTO.UserManagement
{
    public class UserLoginRequestDto
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
