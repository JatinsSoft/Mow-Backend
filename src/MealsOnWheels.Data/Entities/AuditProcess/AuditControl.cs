using MealsOnWheels.Data.Entities.Abstractions;
using MealsOnWheels.Data.Entities.Master;
using MealsOnWheels.Data.Entities.UserManagement;
namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class AuditControl : BaseEntity
    {
        public int AuditId { get; set; }
        public string Name { get; set; } = null!;
        public string Reference { get; set; } = null!;
        public string ControlType { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Domain { get; set; } = null!;
        public bool IsSubControlRequired { get; set; }
        public Audit Audit { get; set; } = null!; //Navigation property
        public ICollection<User> Auditors { get; set; } = new List<User>(); // Navigation property  
        public ICollection<User> Auditees { get; set; } = new List<User>();
        public ICollection<AuditSubControl> SubControls { get; set; } = new List<AuditSubControl>(); // Navigation property 
        public ICollection<Escalation.Escalation> Escalations { get; set; } = new List<Escalation.Escalation>(); // Navigation property
        public string ControlNo { get; set; } = null!;
        public int DomainId { get; set; } // Foreign key
        public Domain Domains { get; set; } = null!; // Navigation property
    }
}

