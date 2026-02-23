using FluentValidation;
using MealsOnWheels.Shared.DTO.PageSetting.MealType;



namespace MealsOnWheels.Shared.Validators.Master
{
    public class MealTypeRequestDtoValidator : AbstractValidator<MealTypeRequestDto>
    {

        public MealTypeRequestDtoValidator()
        {
            
            RuleFor(x => x.MealCategory)
             .Cascade(CascadeMode.Stop)
             .NotNull().WithMessage("Meal Category is mandatory")
             .NotEmpty().WithMessage("Meal Category is mandatory")
             .MaximumLength(3).WithMessage("Meal Category cannot be more than 3 characters.");


            RuleFor(x => x.MealName)
             .Cascade(CascadeMode.Stop)
             .NotNull().WithMessage("Meal Name is mandatory")
             .NotEmpty().WithMessage("Meal Name is mandatory")
             .MaximumLength(50).WithMessage("Meal Name cannot be more than 50 characters.");

            RuleFor(x => x.ShortName)
               .Cascade(CascadeMode.Stop)
               .NotNull().WithMessage("Short Name is required.")
               .NotEmpty().WithMessage("Please enter the short name")
               .MaximumLength(5).WithMessage("Short Name cannot be more than 5 characters.");

        }
    }
}
