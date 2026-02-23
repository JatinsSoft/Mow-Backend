namespace MealsOnWheels.Data.Entities.AuditLogs
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string? EntityName { get; set; }
        public string? EntityKey { get; set; }
        public string? State { get; set; }
        public DateTime Timestamp { get; set; }
        public string? UserName { get; set; } = "mahesh";
        public string? Changes { get; set; }
    }
}
