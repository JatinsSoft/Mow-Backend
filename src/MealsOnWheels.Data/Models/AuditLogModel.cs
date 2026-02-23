namespace MealsOnWheels.Data.Models
{
    public class AuditLogModel
    {
        public int Id { get; set; }
        public string? EntityName { get; set; }
        public string? EntityKey { get; set; }
        public string? State { get; set; }
        public DateTime Timestamp { get; set; }
        public string? UserName { get; set; } = "mahesh";
        public List<DataChangeModel> Changes { get; set; } = new List<DataChangeModel>();
    }
}
