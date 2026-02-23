namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class OtpLog
    {
        public int Id { get; set; }
        public int Otp { get; set; }
        public DateTime OtpGenerationTime { get; set; }
        public DateTime OtpExpiryTime { get; set; }
        public bool IsUsed { get; set; } = false;
        public int UserId { get; set; } // Foreign Key to User
        public User User { get; set; } = null!; //Navigation property
    }
}