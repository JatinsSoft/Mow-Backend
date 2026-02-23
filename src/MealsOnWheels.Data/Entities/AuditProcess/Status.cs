using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class Status : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Type { get; set; } = null!;
    }
}