using MealsOnWheels.Data.Entities.Abstractions;
namespace MealsOnWheels.Data.Entities.Escalation
{
    public class Escalation : BaseEntity
    {
        public string Type { get; set; } = null!;
        public DateTime? EscalationDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int EmailTemplateId { get; set; }
        public string To { get; set; } = null!;
        public string CC { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string MessageBody { get; set; } = null!;
        public int? ReminderDifferenceDays { get; set; }
        public int AuditControlId { get; set; }
        public int AuditSubControlId { get; set; }
        public bool ? IsEmailSend { get; set; }
        public DateTime? EmailSendOn { get; set; }
    }
}
