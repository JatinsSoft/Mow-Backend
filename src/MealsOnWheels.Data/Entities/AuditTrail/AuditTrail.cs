namespace MealsOnWheels.Data.Entities.AuditTrail
{
    public class AuditTrail
    {
        public int Id { get; set; }
        public int AuditId { get; set; }
        public int ControlId { get; set; }
        public int SubControlId { get; set; }
        public string State { get; set; } = null!;
        public string EntityName { get; set; } = null!;
        public string Changes { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public DateTime Timestamp { get; set; }
    }
}