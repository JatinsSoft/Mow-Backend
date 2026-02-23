using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.Notifications
{
    public class Notification : BaseEntity
    {
        public string Subject { get; set; } = null!;
        public string Message { get; set; } = null!;
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadOn { get; set; }
    }
}
