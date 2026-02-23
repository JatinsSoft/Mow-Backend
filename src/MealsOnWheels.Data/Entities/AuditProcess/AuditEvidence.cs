using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class AuditEvidence : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Type { get; set; } = null!;
        public int StatusId { get; set; }
        public Status? Status { get; set; } = null!;                           // Navigation property  
        public int? AuditSubControlId { get; set; }
        public ICollection<EvidenceFileUpload> FileUploads { get; set; } = new List<EvidenceFileUpload>(); // Navigation property
        public ICollection<EvidenceRemark>? Remark { get; set; } = null;
    }
}
