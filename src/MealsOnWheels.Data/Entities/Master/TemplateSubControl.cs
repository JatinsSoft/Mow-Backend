using MealsOnWheels.Data.Entities.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Data.Entities.Master
{
    public  class TemplateSubControl: BaseEntity
    {
        public int TemplateControlId { get; set; } // Foreign key
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string MinimumEffectiveness { get; set; } = null!;
        public int CompletionDays { get; set; }
        public bool IsSpecialInterest { get; set; }
        public int AuditeeId { get; set; }
        public ICollection<TemplateEvidence> TemplateEvidences { get; set; } = new List<TemplateEvidence>(); // Navigation property
        public int SubControlId { get; set; } // Foreign key
        public string SubControlNo { get; set; } = null!;
        public string MinimumEffectivenessOE { get; set; } = null!;
    }
}
