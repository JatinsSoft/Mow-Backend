using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Data.MOWModels
{
    public class MowEmailTemplate
    {
        public int Id { get; set; }
        public string? TemplateName { get; set; }
        public string? EmailTemplate { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
