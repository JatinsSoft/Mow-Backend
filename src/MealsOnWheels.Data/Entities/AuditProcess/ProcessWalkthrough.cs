using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class ProcessWalkthrough : BaseEntity
    {
        public DateTime MeetingDate { get; set; }
        public DateTime LastDateSubmission { get; set; }
        public string Notes { get; set; } = null!;
        public bool IsSavsDraft { get; set; }
        public int AuditControlId { get; set; }
        public int? AuditSubControlId { get; set; }
        public ICollection<ControlFileUpload> ControlFileUploads { get; set; } = new List<ControlFileUpload>(); // Navigation property
        public ICollection<ControlRemark> ControlRemarks { get; set; } = new List<ControlRemark>(); // Navigation property
        public List<AuditSubControl> AuditSubControl = new List<AuditSubControl>(); // Navigation property
    }
}