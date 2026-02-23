

namespace MealsOnWheels.Shared.DTO.MasterData
{
    public class ReferrerDto
    {
        public long Id { get; set; }
        public string ReferrerName { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }

    }
    public class ReferrerResponseDto
    {
        public long Id { get; set; }

        public long? ReferrerId { get; set; }

        public string? ReferrerName { get; set; }

        public string? Status { get; set; }

        public DateTime Createddate { get; set; }

        public DateTime? ChangedDate { get; set; }

        public long SystemOwner { get; set; }

        public long? SystemChangedBy { get; set; }
    }
}
