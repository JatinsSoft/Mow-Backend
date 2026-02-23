using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.AuditProcess
{
    public class ControlFileUpload: BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Path { get; set; } = null!;
        public string Type { get; set; } = null!;
        public int? ControlObservationId { get; set; }
        public int? ProcessWalkthroughId { get; set; }
        public int? ControlEffectivenessId { get; set; }
    }
}
