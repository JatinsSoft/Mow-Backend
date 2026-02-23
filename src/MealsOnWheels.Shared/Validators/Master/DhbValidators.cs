using FluentValidation;
using MealsOnWheels.Shared.DTO.MasterData;


namespace MealsOnWheels.Shared.Validators.Master
{
    public class DhbValidators : AbstractValidator<DhbRequestDto>
    {

        public DhbValidators()
        {
            RuleFor(x => x.DhbName).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("District name is mandatory")
                .NotEmpty().WithMessage("District Name is mandatory")
                .MaximumLength(128).WithMessage("District Name cannot be more than 128 characters.");
            RuleFor(x => x.EmailId).Cascade(CascadeMode.Stop)
                 .NotNull().WithMessage("Email is mandatory")
                 .NotEmpty().WithMessage("Email is mandatory")
                 .MaximumLength(128).WithMessage("Email cannot be more than 128 characters.");
            RuleFor(x => x.Address).Cascade(CascadeMode.Stop)
                 .NotNull().WithMessage("Address is mandatory")
                 .NotEmpty().WithMessage("Address is mandatory")
                 .MaximumLength(256).WithMessage("cannot be more than 256 characters.");
            RuleFor(x => x.PrimaryCno).Cascade(CascadeMode.Stop)
                 .NotNull().WithMessage("Primary Contact is mandatory")
                 .NotEmpty().WithMessage("Primary Contact is mandatory")
                 .MaximumLength(12).WithMessage("Cannot be more than 12 digits.");
            RuleFor(x => x.AlternateCno).Cascade(CascadeMode.Stop)
                 .NotNull().WithMessage("Alternative Contact is mandatory")
                 .NotEmpty().WithMessage("Alternative Contact is mandatory")
                 .MaximumLength(12).WithMessage("Cannot be more than 12 digits.");
            RuleFor(x => x.CityId).Cascade(CascadeMode.Stop)
                 .NotNull().WithMessage("Please select city")
                 .NotEmpty().WithMessage("City is mandatory")
                 .WithMessage("City is mandatory");
            RuleFor(x => x.Zipcode).Cascade(CascadeMode.Stop)
                 .NotNull().WithMessage("Please enter zipcode")
                 .NotEmpty().WithMessage("Zipcode is mandatory")
                 .MaximumLength(8).WithMessage("Cannot be more than 8 digits.");

        }
    }
}
