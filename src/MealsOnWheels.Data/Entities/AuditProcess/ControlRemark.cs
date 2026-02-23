using MealsOnWheels.Data.Entities.Abstractions;
using MealsOnWheels.Data.Entities.UserManagement;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class ControlRemark : BaseEntity
    {
        public string Description { get; set; } = null!;
        public DateTime RemarkDateTime { get; set; }
        public string Type { get; set; } = null!;
        public int UserId { get; set; }
        public User? User { get; set; } = null!;
        public int? ControlObservationId { get; set; }
        public int? ProcessWalkthroughId { get; set; }
        public int? ControlEffectivenessId { get; set; }
    }
}
