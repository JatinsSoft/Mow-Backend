using MealsOnWheels.Data.Entities.Abstractions;
using MealsOnWheels.Data.Entities.UserManagement;

namespace MealsOnWheels.Data.Entities.Master
{
    public class SubControl : BaseEntity
    {
        public string Number { get; set; } = null!;
        public string Name { get; set; } = null!;       
        public string Description { get; set; } = null!;
        public string MinimumEffectiveness { get; set; } = null!;
        public string MinimumEffectivenessOE { get; set; } = null!;
        public int CompletionDays { get; set; }
        public bool IsSpecialInterest { get; set; }
        public int ControlId { get; set; } // Foreign key
        public Control Control { get; set; } = null!; // Navigation property
        public int AuditeeId { get; set; }
        public User User { get; set; } = null!; // Navigation Property 
        public ICollection<Evidence> Evidences { get; set; } = new List<Evidence>(); // Navigation property
    }
}
