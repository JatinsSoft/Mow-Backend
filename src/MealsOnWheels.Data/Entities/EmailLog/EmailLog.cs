using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.EmailLog
{
    public class EmailLog : BaseEntity
    {
        public string Subject { get; set; } = null!;
        public string ToEmail { get; set; } = null!;
        public string CCEmail { get; set; } = null!;
        public string BCCEmail { get; set; } = null!;
        public string EmailBody { get; set; } = null!;
        public bool EmailStatus { get; set; } = false;
        public int EmailAttempts { get; set; } = 0!;
        public int? SentBy { get; set; }
        public DateTime? SentOn { get; set; }
        public string? AttachFileName { get; set; } = null!;
        public string? AttachFilePath { get; set; } = null!;
    }
}
