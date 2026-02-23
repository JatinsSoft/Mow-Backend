using FluentValidation;
using MealsOnWheels.Shared.DTO.PageSetting.MealPrice;

namespace MealsOnWheels.Shared.Validators.Master.MealPrice
{
    public class MealPriceRequestDtoValidator : AbstractValidator<MealPriceRequestDto>
    {
        [Obsolete]
        public MealPriceRequestDtoValidator()
        {
<<<<<<< HEAD
            RuleFor(x => x.District)
                .NotEmpty().MaximumLength(500);

            RuleFor(x => x.Kitchen)
                .NotEmpty().MaximumLength(500);

            RuleFor(x => x.CostCentre)
                .NotEmpty().MaximumLength(500);

            RuleFor(x => x.MowKitchenId)
                .GreaterThan(0);

            RuleFor(x => x.UnitSellingPrice)
                .GreaterThan(1.0)   // FRS: must be > 1 NZD
                .WithMessage("Unit Selling Price must be greater than 1 NZD.");
=======

            RuleFor(x => x.MealCategory)
                .NotNull().WithMessage("Meal category is required.")
                .NotEmpty().WithMessage("Meal category is required.")
                .Length(1, 3).WithMessage("Meal category must be between 1 and 3 characters.");

            RuleFor(x => x.SubsidyAmount)
                .NotNull().WithMessage("Subsidy amount is required.")
                .GreaterThanOrEqualTo(0).WithMessage("Subsidy amount must be greater than or equal to 0.")
                .ScalePrecision(8, 20).WithMessage("Subsidy amount must be a decimal with up to 20 digits in total and 8 decimal places.");
            ;

            RuleFor(x => x.RecipeAmount)
                .NotNull().WithMessage("Recipe amount is required.")
                .GreaterThanOrEqualTo(0).WithMessage("Recipe amount must be greater than or equal to 0.")
                .ScalePrecision(8, 20).WithMessage("Subsidy amount must be a decimal with up to 20 digits in total and 8 decimal places.");


            RuleFor(x => x.TotalAmount)
                .NotNull().WithMessage("Total amount is required.")
                .GreaterThanOrEqualTo(0).WithMessage("Total amount must be greater than or equal to 0.")
                .ScalePrecision(8, 20).WithMessage("Subsidy amount must be a decimal with up to 20 digits in total and 8 decimal places.");


            RuleFor(x => x.SystemOwner)
                .NotNull().WithMessage("System owner is required.");
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        }
    }
}
