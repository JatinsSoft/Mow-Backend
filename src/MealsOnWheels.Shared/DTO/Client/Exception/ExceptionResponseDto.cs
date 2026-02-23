namespace MealsOnWheels.Shared.DTO.Client.Exception
{
    public class ExceptionResponseDto
    {
        public long Id { get; set; }
        public long ClientId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Status { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? UpdatedByUser { get; set; }
    }
}
