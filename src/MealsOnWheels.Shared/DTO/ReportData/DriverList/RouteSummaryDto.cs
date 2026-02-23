

namespace MealsOnWheels.Shared.DTO.ReportData.DriverList
{
    public  class RouteSummaryDto
    {
        public long MN { get; set; }
        public long FMN { get; set; }
        public long STD { get; set; }
        public long SM { get; set; }
        public long FSM { get; set; }
        public long DS { get; set; }
        public long FDS { get; set; }
        public long FSD { get; set; }
        public long SD { get; set; }
        public long SDS { get; set; }
        public long Mains { get; set; }
        public long Desserts { get; set; }
        public long FrozenMains { get; set; }
        public long FrozenDesserts { get; set; }
        public long ClientCount { get; set; }
        public string RouteName { get; set; }
        public string OrderDate { get; set; } 
        public int Quantity { get; set; }


    }
}

