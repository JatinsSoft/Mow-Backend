using MealsOnWheels.Data.Entities.Abstractions;
using MealsOnWheels.Data.Entities.UserManagement;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class ControlEffectiveness : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public DateTime EnquiryDate { get; set; }
        public string EvidenceInspected { get; set; } = null!;
        public string IntervieweeInformation { get; set; } = null!;
        public string TestPerformedResult { get; set; } = null!;
        public int StatusId { get; set; }
        public Status Status { get; set; } = null!;  // Navigation property  
        public string ReviewFinding { get; set; } = null!;
        public string TODTestPerformedResult { get; set; } = null!;
        public int TODStatusId { get; set; }       
        public string TOETestPerformedResult { get; set; } = null!;
        public int TOEStatusId { get; set; }      
        public int AuditSubControlId { get; set; }
        public AuditSubControl AuditSubControl { get; set; } = null!; // Navigation property
        public ICollection<ControlFileUpload> ControlFileUploads { get; set; } = new List<ControlFileUpload>(); // Navigation property
        public ICollection<ControlRemark> ControlRemarks { get; set; } = new List<ControlRemark>(); // Navigation property
    }
}