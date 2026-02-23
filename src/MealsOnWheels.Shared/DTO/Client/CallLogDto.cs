namespace MealsOnWheels.Shared.DTO.Client
{
    public class CallLogDto
    {
        public long Id { get; set; }
        public long? CallLogId { get; set; }
        public DateTime? DateTime { get; set; }
        public string? Details { get; set; }
        public string? UpdateByEmail { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ChangedDate { get; set; }
        public long? SystemOwner { get; set; }
        public long? SystemChangedBy { get; set; }
        public DateTime? IncidentDate { get; set; }
        public DateTime? CallLogFutureDate { get; set; }
    }
}
