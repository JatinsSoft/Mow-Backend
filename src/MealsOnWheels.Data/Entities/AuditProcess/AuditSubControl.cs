using MealsOnWheels.Data.Entities.Abstractions;
using MealsOnWheels.Data.Entities.UserManagement;
namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class AuditSubControl : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string MinimumEffectiveness { get; set; } = null!;
        public int CompletionDays { get; set; }
        public bool IsSpecialInterest { get; set; }
        public int StatusId { get; set; }
        public int AuditControlId { get; set; }
        public bool IsWorkflowClosed { get; set; } = false;
        public AuditControl AuditControl { get; set; } = null!; //Navigation property
        public ICollection<User> Auditees { get; set; } = new List<User>();
        public ICollection<AuditEvidence> Evidences { get; set; } = new List<AuditEvidence>(); // Navigation property
        public ICollection<ControlObservation> ControlObservations { get; set; } = new List<ControlObservation>(); // Navigation property
        public ControlEffectiveness ControlEffectiveness { get; set; } = null!; // Navigation property
        public string SubControlNo { get; set; } = null!;
        public Status? Status { get; set; } = null!; // Navigation property  
        public string MinimumEffectivenessOE { get; set; } = null!;
    }
}