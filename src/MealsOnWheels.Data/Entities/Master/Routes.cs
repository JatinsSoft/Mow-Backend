using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Data.Entities.Master
{
  
    public class Routes
    {
        public int Id { get; set; }
        public string RouteName { get; set; } = "";
        public int KitchenId { get; set; }
        public int DriverAssociationId { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdateOn { get; set; }
    }
}
