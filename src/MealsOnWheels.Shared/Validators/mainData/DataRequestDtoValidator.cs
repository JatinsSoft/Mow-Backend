using FluentValidation;
using MealsOnWheels.Shared.DTO.MainData;

namespace MealsOnWheels.Shared.Validators.Schedular
{
    public class DataRequestDtoValidator : AbstractValidator<DataRequestDto>
    {
        public DataRequestDtoValidator()
        {
            RuleFor(x => x.RequestType)
                .NotEmpty()
                .NotNull().MaximumLength(100)
                .WithMessage("Type cannot be empty");
            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(10)
                .WithMessage("page length too less");
        }
    }
}
