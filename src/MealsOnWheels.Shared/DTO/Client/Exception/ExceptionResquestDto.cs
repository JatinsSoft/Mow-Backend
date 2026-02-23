
namespace MealsOnWheels.Shared.DTO.Client.Exception
{
    public class ExceptionResquestDto
    {
        public ExceptionResponseDto Exception { get; set; }
        public List<ExceptionItemDto>? ExceptionItems { get; set; }
    }

}
