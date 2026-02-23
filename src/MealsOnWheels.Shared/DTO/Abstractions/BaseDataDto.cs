namespace MealsOnWheels.Shared.DTO.Abstractions
{
    public abstract class BaseDataDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }        
        public int? UpdatedBy { get; set; }
    }
}