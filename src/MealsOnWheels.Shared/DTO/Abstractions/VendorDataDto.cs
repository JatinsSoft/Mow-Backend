

namespace MealsOnWheels.Shared.DTO.Abstractions
{
    public abstract class VendorDataDto : BaseDataDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? BusinessSPOCS { get; set; } 
        public string? CriticalityServices { get; set; } 
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}