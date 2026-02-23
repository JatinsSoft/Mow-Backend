using MealsOnWheels.Data.Entities.UserManagement;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class AuditeeSubControlUser
    {
        public int AuditSubControlId { get; set; }
        public AuditSubControl AuditSubControl { get; set; } = null!; //Navigation property
        public int UserId { get; set; }
        public User User { get; set; } = null!; //Navigation property
    }
}
