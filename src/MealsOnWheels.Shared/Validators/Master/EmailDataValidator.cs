using FluentValidation;
using MealsOnWheels.Shared.DTO.MasterData;

namespace MealsOnWheels.Shared.Validators.Master
{
    public class EmailDataValidator :  AbstractValidator<EmailData>
    {
        public EmailDataValidator()
        {
            RuleFor(x => x.ToEmailAddress)
                 .NotEmpty()
                 .NotNull()
                 .WithMessage("To EmailAddress can not be null/empty.");
            RuleFor(x => x.FromEmailAddress)
                 .NotEmpty()
                 .NotNull()
                .WithMessage("From EmailAddress can not be null/empty.");
            RuleFor(x => x.Subject)
                .NotEmpty()
                .NotNull()
                .WithMessage("Subject can not be null/empty.");
        }
    }
}

