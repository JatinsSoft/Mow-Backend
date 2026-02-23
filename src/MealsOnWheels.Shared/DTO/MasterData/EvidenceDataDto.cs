using MealsOnWheels.Shared.DTO.Abstractions;
namespace MealsOnWheels.Shared.DTO.MasterData
{
    public class EvidenceDataDto : BaseDataDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Type { get; set; } = null!;

    }
}
