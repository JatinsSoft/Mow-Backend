using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Shared.DTO.Client
{

    
    public class MealInfoDto
    {
        public long UserId { get; set; }
        public string FirstName { get; set; }
        public string RouteName { get; set; }
        public string MealCategory { get; set; }
        public long MealTypeId { get; set; }
        public string MealName { get; set; }
        public int Quantity { get; set; }
        public string SpecialInstructions { get; set; }
        public string OtherDetails { get; set; }
    }

}
