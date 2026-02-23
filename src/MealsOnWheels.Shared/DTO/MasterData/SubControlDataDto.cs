using MealsOnWheels.Shared.DTO.Abstractions;

namespace MealsOnWheels.Shared.DTO.MasterData
{
    public class SubControlDataDto : BaseDataDto
    {
        public string Number { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string MinimumEffectiveness { get; set; } = null!;
        public string MinimumEffectivenessOE { get; set; } = null!;
        public string CompletionDays { get; set; } = null!;
        public bool IsSpecialInterest { get; set; }
        public int AuditeeId { get; set; }
        public int ControlId { get; set; }
        public ICollection<EvidenceDataDto> Evidences { get; set; } = new List<EvidenceDataDto>();
    }
}
