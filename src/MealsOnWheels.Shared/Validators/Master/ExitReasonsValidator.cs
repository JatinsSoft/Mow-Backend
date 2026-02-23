using FluentValidation;
using MealsOnWheels.Shared.DTO.MasterData;
namespace MealsOnWheels.Shared.Validators.Master
{
    public class ExitReasonsValidator:AbstractValidator<ExitReasonsDto>
    {
        public ExitReasonsValidator()
        {
            RuleFor(x => x.ExitReason).NotNull().NotEmpty().WithMessage("Please enter an Exit Reason.").MaximumLength(128).WithMessage("Exit Reason cannot exceed 128 characters.");
        }
    }
}
