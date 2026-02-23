
namespace MealsOnWheels.Shared.DTO.Request.Client
{
    public class ExceptionReportDto
    {
        public long ClientId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int Quantity { get; set; } = 0;
        public string? RouteName { get; set; }
        public string? ChangeType { get; set; }
        public string? MealCategory { get; set; }
        public string? MealName { get; set; }
        public string? Spl_inst_name { get; set; }
        public string? Details { get; set; }
    }
}
