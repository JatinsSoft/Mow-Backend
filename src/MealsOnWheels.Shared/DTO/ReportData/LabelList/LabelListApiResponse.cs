using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Shared.DTO.ReportData.LabelList
{
 
    public class LabelListApiResponse
    {
        public string MealCategory { get; set; }
        public string MealName { get; set; }
        public int? MealQuantity { get; set; }
        public string OrderDate { get; set; }
        public string RouteName { get; set; }
        public string Status { get; set; }
    }
}
