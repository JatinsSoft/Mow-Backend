

using MealsOnWheels.Data.Entities.Abstractions;
using MealsOnWheels.Data.Entities.AuditProcess;


namespace MealsOnWheels.Data.Entities.Master
{
    public class Vendor : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int IndustryId { get; set; } // Foreign Key to Industry
        public Industry Industry { get; set; } = null!; // Navigation Property 
        public ICollection<Audit> Audits { get; set; } = new List<Audit>(); // Navigation property
        public string BusinessSPOCS { get; set; } = null!;
        public string CriticalityServices { get; set; } = null!;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

    }
}
