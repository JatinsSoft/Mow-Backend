using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Shared.DTO.MasterData
{
    public class OrderItemDetailsDto
    {
        public string OrderId { get; set; } = string.Empty;
        public long? MealTypeId { get; set; }
        public long? ClientId { get; set; }
        public string? MealCategory { get; set; }
        public string? OrderDate { get; set; }
        public int? Quantity { get; set; }
        public string MealTypeName { get; set; } = string.Empty;
        public string FeedbackDetails { get; set; } = string.Empty;
        public string FeedbackType { get; set; } = string.Empty;
        public string CustomType { get; set; } = string.Empty;
        public long UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}
