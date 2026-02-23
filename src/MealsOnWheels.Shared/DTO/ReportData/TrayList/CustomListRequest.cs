using System;

namespace MealsOnWheels.Shared.DTO.ReportData.TrayList
{
    public class CustomListRequest
    {
       public long? KitchenId { get; set; }
       public DateTime? Type { get; set; }
       public DateTime? FromDate { get; set; } = null!;
       public DateTime? ToDate { get; set; } = null!;
        public string? ToEmailAddress { get; set; }

    }

    public class TrayListRequest
    {
        public long? KitchenId { get; set; }
        public int? Type { get; set; }
        public DateTime? FromDate { get; set; } = null!;
        public DateTime? ToDate { get; set; } = null!;
        public string? ToEmailAddress { get; set; }

    }
}
