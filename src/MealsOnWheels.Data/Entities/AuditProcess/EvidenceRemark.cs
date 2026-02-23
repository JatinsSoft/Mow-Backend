using MealsOnWheels.Data.Entities.Abstractions;
using MealsOnWheels.Data.Entities.UserManagement;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class EvidenceRemark : BaseEntity
    {      
        public string Description { get; set; } = null!;
        public DateTime RemarkDateTime { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; } = null!;
        public int? EvidenceFileUploadId { get; set; }
        public int? AuditEvidenceId { get; set; }

    }
}
