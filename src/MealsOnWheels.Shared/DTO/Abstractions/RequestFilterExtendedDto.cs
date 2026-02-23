namespace MealsOnWheels.Shared.DTO.Abstractions
{
    public abstract class RequestFilterExtendedDto : RequestFilterDto
    {
        public string? OrderByField { get; set; }
        public string? OrderByDirection { get; set; }
    }
}
