using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class UserLogin : BaseEntity
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string SecurityStamp { get; set; } = null!;
        public int FailedLoginAttempt { get; set; } = 0!;
        public DateTime? LockoutTill { get; set; } = null!;
        public int UserId { get; set; } // Foreign Key to User
        public User User { get; set; } = null!; // Navigation Property 
    }
}