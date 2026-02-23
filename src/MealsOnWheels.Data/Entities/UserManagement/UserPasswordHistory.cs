using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class UserPasswordHistory : BaseEntity
    {
        public string Password { get; set; } = null!;
        public int UserId { get; set; } // Foreign Key to User
        public User User { get; set; } = null!; // Navigation Property 
    }
}