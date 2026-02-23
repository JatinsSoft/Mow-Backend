using MealsOnWheels.Data.Entities.Abstractions;
using MealsOnWheels.Data.Entities.Master;
using MealsOnWheels.Data.Entities.UserManagement;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class Audit : BaseEntity
    {
        public int AuditTypeId { get; set; }
        public AuditType AuditType { get; set; } = null!; // Navigation property
        public int? VendorId { get; set; }
        public Vendor? Vendor { get; set; } = null!; // Navigation property
        public int? IndustryId { get; set; }
        public Industry? Industry { get; set; } // Navigation property
        public int TemplateId { get; set; }
        public Template Template { get; set; } = null!; // Navigation property
        public int StatusId { get; set; }
        public Status Status { get; set; } = null!; // Navigation property  
        public DateTime ReviewStartMonth { get; set; }
        public DateTime ReviewEndMonth { get; set; }
        public DateTime AuditStartDate { get; set; }
        public DateTime AuditEndDate { get; set; }
        public string? TODTOE { get; set; }
        public string? Scope { get; set; }
        public ICollection<User> Auditors { get; set; } = new List<User>(); // Navigation property  
        public ICollection<User> Auditees { get; set; } = new List<User>(); // Navigation property  
        public ICollection<AuditControl> Controls { get; set; } = new List<AuditControl>(); // Navigation property
        public ICollection<ScopeFileUpload> ScopeFileUploads { get; set; } = new List<ScopeFileUpload>(); // Navigation property
    }
}