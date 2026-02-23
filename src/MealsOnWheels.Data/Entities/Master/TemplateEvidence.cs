using MealsOnWheels.Data.Entities.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Data.Entities.Master
{
    public  class TemplateEvidence :BaseEntity
    {
        public int TemplateSubControlId { get; set; } // Foreign key
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Type { get; set; } = null!;

    }
}
