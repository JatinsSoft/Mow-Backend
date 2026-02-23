using MealsOnWheels.Data.Entities.Abstractions;
using MealsOnWheels.Data.Entities.AuditProcess;

namespace MealsOnWheels.Data.Entities.Master
{
    public class AuditType : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        
        public ICollection<Audit> Audits { get; set; } = new List<Audit>(); // Navigation property
    }
}