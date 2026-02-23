using MealsOnWheels.Data.Entities.Abstractions;

namespace MealsOnWheels.Data.Entities.Master
{
    public class Application : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int BusinessOwnerId { get; set; }
        public string BusinessOwnerTitle { get; set; } = null!;
        public string BusinessOwnerGroup { get; set; } = null!;
        public int SysteMealsOnWheelsnerId { get; set; }
        public string SysteMealsOnWheelsnerTitle { get; set; } = null!;
        public string SysteMealsOnWheelsnerGroup { get; set; } = null!;
        public string? HostingType { get; set; }
        public string? DevelopedBy { get; set; }
        public string? SupportedBy { get; set; }
        public bool IsPII { get; set; }
        public DateTime? SystemGoLive { get; set; }
        public bool IsAuthEnable { get; set; }
    }
}
