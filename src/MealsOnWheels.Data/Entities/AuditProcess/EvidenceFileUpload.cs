using MealsOnWheels.Data.Entities.Abstractions;
using MealsOnWheels.Data.Entities.UserManagement;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class EvidenceFileUpload : BaseEntity
    {
       
        public string Name { get; set; } = null!;
        public string Path { get; set; } = null!;        
        public int StatusId { get; set; }
        public Status Status { get; set; } = null!;                           // Navigation property  
        public int? AuditEvidenceId { get; set; }
        public string DocType { get; set; } = null!;
        public ICollection<EvidenceRemark> Remarks { get; set; } = new List<EvidenceRemark>();
    }
}
