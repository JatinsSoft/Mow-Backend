using FluentValidation;
using MealsOnWheels.Shared.DTO.MasterData;
namespace MealsOnWheels.Shared.Validators.PageSetting.City
{
    public class CityRequestDtoValidator : AbstractValidator<CityRequestDto>
    {
        public CityRequestDtoValidator()
        {
            
            RuleFor(x => x.Name).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("City name is mandatory")
                .NotEmpty().WithMessage("City Name is mandatory")
                .MaximumLength(128).WithMessage("City Name cannot be more than 128 characters.");
        }
    }
}
