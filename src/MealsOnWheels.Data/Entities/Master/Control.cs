using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.Master
{
    public class Control : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Reference { get; set; } = null!;
        public string ControlType { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Domain { get; set; } = null!;
        public bool IsSubControlRequired { get; set; }
        public ICollection<SubControl> SubControls { get; set; } = new List<SubControl>(); // Navigation property      

        public ICollection<Template> Templates { get; set; } = new List<Template>(); // Navigation property

        public ICollection<ControlTemplate> ControlTemplates { get; set; } = new List<ControlTemplate>(); // Navigation property
        public int DomainId { get; set; } // Foreign key
        public Domain Domains { get; set; } = null!; // Navigation property
    }
}
