
namespace MealsOnWheels.Shared.DTO.ReportData.DriverList
{

    public class SplitInstruction
    {
        public long OrderId { get; set; }
        public long OrderItemId { get; set; }
        public string OrderDate { get; set; }
        public int Quantity { get; set; }
        public string SplitValue { get; set; }
        public long MealTypeId { get; set; }
        public long ClientId { get; set; }
    }

    public class DriverOrderDto
    {
       
        public long RouteId { get; set; }
        public string FullName { get; set; }
        public string KitchenName { get; set; }
        public string RouteName { get; set; }
        public long ClientId { get; set; }
        public string Address { get; set; }
        public string OrderDate { get; set; }
        public string DeliveryInstruction { get; set; }
        public string MealQty{ get; set; }
        public string Label { get; set; }
        public string DriverNote { get; set; }
    }
}
