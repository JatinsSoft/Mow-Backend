using MealsOnWheels.Data.Entities.UserManagement;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class AuditeeUser
    {
        public int AuditId { get; set; }
        public Audit Audit { get; set; } = null!; //Navigation property
        public int UserId { get; set; }
        public User User { get; set; } = null!; //Navigation property


    }
}
