using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.Master
{
    public class TemplateControl : BaseEntity
    {
        public int TemplateId { get; set; } // foriegn key
        public string Name { get; set; } = null!;
        public string Reference { get; set; } = null!;
        public string ControlType { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Domain { get; set; } = null!;
        public bool IsSubControlRequired { get; set; }

        public string ControlNo{ get; set; } = null!;

        public ICollection<TemplateSubControl> TemplateSubControls { get; set; } = new List<TemplateSubControl>();  // Navigation property

        public int ControlId { get; set; } // foriegn key
        public int DomainId { get; set; } // Foreign key
        public Domain Domains { get; set; } = null!; // Navigation property

    }
}