using FluentValidation;
using MealsOnWheels.Shared.DTO.Client;


namespace MealsOnWheels.Shared.Validators.Master.Client
{
    public class ClientBasicDetailValidator : AbstractValidator<ClientDetailRequestDto>
    {
        public ClientBasicDetailValidator()
        {


            RuleFor(x => x.FirstName).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Please enter the first name")
                .NotEmpty().WithMessage("PleaseEnter First Name")
                .MaximumLength(128).WithMessage("first Name cannot be more than 128 characters.");
            RuleFor(x => x.LastName).Cascade(CascadeMode.Stop)
               .NotNull().WithMessage("Please enter the last name")
               .NotEmpty().WithMessage("PleaseEnter last Name")
               .MaximumLength(128).WithMessage("last Name cannot be more than 128 characters.");
            RuleFor(x => x.Address1).Cascade(CascadeMode.Stop)
              .NotNull().WithMessage("Please enter the address line 1")
              .NotEmpty().WithMessage("PleaseEnter address line 1")
              .MaximumLength(256).WithMessage("Address Line 1 cannot exceed 256 characters.");
            RuleFor(x => x.Suburb).Cascade(CascadeMode.Stop)
             .NotNull().WithMessage("Please enter the suburb")
             .NotEmpty().WithMessage("Please enter suburb")
             .MaximumLength(128).WithMessage("suburb cannot be more than 128 characters.");
            RuleFor(x => x.DeliveryInstruction).Cascade(CascadeMode.Stop)
           .NotNull().WithMessage("Delivery In enter the delivery instruction")
           .NotEmpty().WithMessage("Please enter delivery instruction")
           .MaximumLength(256).WithMessage("delivery instruction cannot be more than 256 characters.");
            RuleFor(x => x.OracleId)
                 .MaximumLength(128).WithMessage("Oracale Id cannot be more than 128 characters.");

            RuleFor(x => x.MowDhbId)
                 .NotNull()
                .WithMessage("Please select a DHB");

            RuleFor(x => x.MowKitchenId)
               .NotNull()
               .WithMessage("Please select a kitchen");

            RuleFor(x => x.Title)
     .NotEmpty()
     .WithMessage("Please select a Title");

            RuleFor(x => x.MowRoutesId)
               .NotNull()
               .WithMessage("Please select a route");

            RuleFor(x => x.SequenceNo)
                     .NotNull()
                     .WithMessage("Please enter a sequence No")
                     .InclusiveBetween(1, 999999999)
                     .WithMessage("Sequence No must be between 1 and 999999999");

            RuleFor(x => x.EmailId)
        .Cascade(CascadeMode.Stop)
        .MaximumLength(128).WithMessage("Email cannot be more than 128 characters.")
        .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").When(x => !string.IsNullOrWhiteSpace(x.EmailId)).WithMessage("Invalid email format.");



            RuleFor(x => x.PhoneNumber)
.Cascade(CascadeMode.Stop)
.Matches(@"^\d{6,12}$").When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber)).WithMessage("Phone number must be between 6 and 12 digits.");


            RuleFor(x => x.Zipcode)
    .Cascade(CascadeMode.Stop)
    .NotEmpty().WithMessage("Enter a valid zipcode.")
    .Matches(@"^\d{4,8}$").WithMessage("Zip Code must be numeric and up to 8 digits.");

        }
    }
}

