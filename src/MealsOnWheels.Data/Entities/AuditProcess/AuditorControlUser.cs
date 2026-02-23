using MealsOnWheels.Data.Entities.UserManagement;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class AuditorControlUser
    {
        public int AuditControlId { get; set; }
        public AuditControl AuditControl { get; set; } = null!; //Navigation property
        public int UserId { get; set; }
        public User User { get; set; } = null!; //Navigation property

    }
}
