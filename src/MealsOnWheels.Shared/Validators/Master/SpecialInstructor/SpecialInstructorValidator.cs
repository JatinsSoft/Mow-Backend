using FluentValidation;
using MealsOnWheels.Shared.DTO.MasterData.SpecialInstruction;

namespace MealsOnWheels.Shared.Validators.Master.SpecialInstructor
{
   
    public class SpecialInstructorValidator : AbstractValidator<SpecialInstructionRequestDto>
    {
        public SpecialInstructorValidator()
        {
            RuleFor(x => x.SplInstName).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Special instruction name is mandatory")
                .NotEmpty().WithMessage("Special instruction name is mandatory")
                .MaximumLength(128).WithMessage("Special instruction name cannot be more than 128 characters.");
            RuleFor(x => x.MealTypeId).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Meal Type is mandatory")
                .NotEmpty().WithMessage("Meal Type is mandatory");


        }
    }
}
