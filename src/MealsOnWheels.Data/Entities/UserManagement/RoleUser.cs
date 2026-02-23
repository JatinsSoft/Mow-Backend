namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class RoleUser
    {
        public int RoleId { get; set; }
        public Role Role { get; set; } = null!; //Navigation property
        public int UserId { get; set; }
        public User User { get; set; } = null!; //Navigation property
    }
}