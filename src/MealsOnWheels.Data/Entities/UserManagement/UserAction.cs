using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.UserManagement
{
    public class UserAction : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public ICollection<UserLog> UserLogs { get; set; } = new List<UserLog>(); //Navigation property
    }
}