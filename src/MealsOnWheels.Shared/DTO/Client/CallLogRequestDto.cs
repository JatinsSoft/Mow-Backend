namespace MealsOnWheels.Shared.DTO.Client
{
    public class CallLogRequestDto
    {
        public long Id { get; set; }
        public string? Details { get; set; }
        public long? SystemOwner { get; set; }
        public long ClientId { get; set; }
        public DateTime? IncidenDate { get; set; }
    }
}
