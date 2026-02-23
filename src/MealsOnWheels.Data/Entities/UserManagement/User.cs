using MealsOnWheels.Data.Entities.Abstractions;

using MealsOnWheels.Data.Entities.Master;
using MealsOnWheels.Data.Entities.AuditProcess;

namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class User : BaseEntity
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = string.Empty;
        public string ProfilePhotoPath { get; set; } = string.Empty;
        public bool IsMfa { get; set; } = false;
        public UserLogin UsersLogin { get; set; } = null!; //Navigation property
        public int? VendorId { get; set; } // Foreign Key to Vendor
        public Vendor Vendor { get; set; } = null!; //Navigation property
        public bool IsInternalUser { get; set; } = false;
        public ICollection<Role> Roles { get; set; } = new List<Role>(); // Navigation property
        public ICollection<UserLog> UserLogs { get; set; } = new List<UserLog>(); // Navigation property
        public ICollection<OtpLog> OtpLogs { get; set; } = new List<OtpLog>(); // Navigation property
        public ICollection<UserPasswordHistory> UserPasswordHistories { get; set; } = new List<UserPasswordHistory>(); // Navigation property
        public ICollection<SubControl> SubControls { get; set; } = new List<SubControl>(); // Navigation property
        public ICollection<Audit> AuditorAudits { get; set; } = new List<Audit>(); // Navigation property
        public ICollection<Audit> AudieeAudits { get; set; } = new List<Audit>(); // Navigation property
        public ICollection<AuditControl> AuditorControls { get; set; } = new List<AuditControl>(); // Navigation property
        public ICollection<AuditControl> AudieeControls { get; set; } = new List<AuditControl>(); // Navigation property
        public ICollection<AuditSubControl> AudieeSubControls { get; set; } = new List<AuditSubControl>(); // Navigation property
        public ICollection<ControlEffectiveness> controlEffectivenesses { get; set; } = new List<ControlEffectiveness>(); // Navigation property
        public ICollection<EvidenceRemark> EvidenceRemarks { get; set; } = new List<EvidenceRemark>(); // Navigation property
        public ICollection<ControlRemark> ControlRemarks { get; set; } = new List<ControlRemark>(); // Navigation property
       
    }
}