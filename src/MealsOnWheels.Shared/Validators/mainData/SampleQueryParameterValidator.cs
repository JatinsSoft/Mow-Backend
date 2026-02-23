using FluentValidation;
using MealsOnWheels.Shared.DTO.MainData;

namespace MealsOnWheels.Shared.Validators.mainData
{
    public class SampleQueryParameterValidator : AbstractValidator<SampleQueryParameter>
    {
        public SampleQueryParameterValidator()
        {
            RuleFor(x => x.SearchQuery)
                .NotEmpty()
                .NotNull().MaximumLength(100)
                .WithMessage("Invalid search query");
        }
    }
}
