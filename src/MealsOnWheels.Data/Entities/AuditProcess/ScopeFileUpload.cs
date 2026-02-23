using MealsOnWheels.Data.Entities.Abstractions;
namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class ScopeFileUpload : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Path { get; set; } = null!;
        public string Type { get; set; } = null!;
        public int AuditId { get; set; } = 0!;
    }
}
