using MealsOnWheels.Data.Entities.Abstractions;
using MealsOnWheels.Data.Entities.AuditProcess;

namespace MealsOnWheels.Data.Entities.Master
{
    public class Template : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;        

        public virtual ICollection<Control> Controls { get; set; } = new List<Control>(); // Navigation property

        public virtual ICollection<TemplateControl> TemplateControls { get; set; } = new List<TemplateControl>(); // Navigation property
        public ICollection<Audit> Audits { get; set; } = new List<Audit>(); // Navigation property
    }
}
