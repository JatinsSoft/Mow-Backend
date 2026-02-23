namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class UserLog
    {
        public int Id { get; set; }
        public DateTime ActionTime { get; set; }
        public string IpAddress { get; set; } = null!;
        public int UserId { get; set; } // Foreign Key to User
        public User User { get; set; } = null!; //Navigation property
        public int UserActionId { get; set; } // Foreign Key to UserAction
        public UserAction UserAction { get; set; } = null!; //Navigation property

    }
}