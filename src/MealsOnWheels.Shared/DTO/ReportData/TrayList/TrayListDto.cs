namespace MealsOnWheels.Shared.DTO.ReportData.TrayList
{
    public class TrayListDto
    {
        public string RouteName { get; set; } // Route name (e.g., "A2 - BRUCE - Glendowie")
        public int TotalMains { get; set; } // Total number of mains
        public List<MealTypeDetails> Mains { get; set; } // List of main meal details
        public int TotalDesserts { get; set; } // Total number of desserts
        public List<MealTypeDetails> Desserts { get; set; } // List of dessert details
        public int TotalFrozenMains { get; set; } // Total number of frozen mains
        public List<MealTypeDetails> FrozenMains { get; set; }
        public int TotalFrozenDesserts { get; set; } // Total number of frozen desserts
        public List<MealTypeDetails> FrozenDesserts { get; set; }
        public string HtmlPdfTemplate { get; set; }
    }

    public class MealTypeDetails
    {
        public string MealName { get; set; } // Name of the meal (e.g., "Standard Meal")
        public int? Quantity { get; set; } // Quantity of the meal
    }
}
