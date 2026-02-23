using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.Master
{
    public class SubControlUser : BaseEntity
    {
        public int SubControlId { get; set; }
        public int UserId { get; set; }
        
    }
}
