using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class ControlObservation : BaseEntity
    {        
        public int PriorityId { get; set; }
        public int RoleId { get; set; }       
        public string Finding { get; set; } = null!;
        public string Recommendation { get; set; } = null!;  
        public string RCASummary { get; set; } = null!;
        public string Notes { get; set; } = null!;
        public ICollection<ControlFileUpload> ControlFileUploads { get; set; } = new List<ControlFileUpload>(); // Navigation property
        public ICollection<ControlRemark> ControlRemarks { get; set; } = new List<ControlRemark>(); // Navigation property

        public DateTime? InitialClosureDate { get; set; }
        public DateTime? RevisedClosureDate { get; set; }
        public DateTime? ActualClosureDate { get; set; }
        public int AuditSubControlId { get; set; }
        public AuditSubControl AuditSubControl { get; set; } = null!; // Navigation property

        public int StatusId { get; set; }
        public Status Status { get; set; } = null!;  // Navigation property  
    }
}
