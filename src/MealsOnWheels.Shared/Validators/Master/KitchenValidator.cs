using FluentValidation;
using MealsOnWheels.Shared.DTO.MasterData;
namespace MealsOnWheels.Shared.Validators.Master
{
    public class KitchenValidator : AbstractValidator<KitchenDataDto>
    {
        public KitchenValidator()
        {
            RuleFor(x => x.KitName).NotNull().NotEmpty().WithMessage("Please enter the kitchen name.").MaximumLength(128).WithMessage("Kitchen Name cannot exceed 128 characters.");
            RuleFor(x => x.EmailId).Cascade(CascadeMode.Stop).NotNull().WithMessage("Please enter a Kitchen email ID").MaximumLength(128).WithMessage("Email cannot be more than 128 characters.").Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").WithMessage("Invalid email format.");
            RuleFor(x => x.PrimaryCno).NotNull().NotEmpty().WithMessage("Enter a valid Contact number.").Matches(@"^\d{6,12}$").WithMessage("Contact number must be between 6 and 12 digits.");
            RuleFor(x => x.KitAddress).NotNull().NotEmpty().WithMessage("Please enter the kitchen address.").MaximumLength(256).WithMessage("Kitchen Address cannot exceed 256 characters.");
            RuleFor(x => x.Zipcode).NotNull().NotEmpty().WithMessage("Enter a valid zipcode.").Matches(@"^\d{4,8}$").WithMessage("Zip Code must be numeric and up to 8 digits.");
            RuleFor(x => x.CutoffTime).NotNull().WithMessage("Please enter Kitchen Cut-Off Time.");
            RuleFor(x => x.ForecastCutoffTime).NotNull().WithMessage("Please enter Kitchen Forecast Cut-Off Time.");
            RuleFor(x => x.CostCenter).NotNull().NotEmpty().WithMessage("Please enter the Cost Center.").MaximumLength(129).WithMessage("Cost Center cannot exceed 129 characters.");
            RuleFor(x => x.DhbNames).NotNull().NotEmpty().WithMessage("Please select at least one DHB Name.");
            RuleFor(x => x.CityName).NotNull().NotEmpty().WithMessage("Please enter the City Name.");
            RuleFor(x => x.Status).NotNull().NotEmpty().WithMessage("Status is required.").MaximumLength(8).WithMessage("Status cannot exceed 8 characters.");
            RuleFor(x => x.DriversNote).NotEmpty().WithMessage("Please enter Driver’s Note"); 
        }
    }
}
