

using FluentValidation;
using MealsOnWheels.Shared.DTO.MasterData;

namespace MealsOnWheels.Shared.Validators.Master
{
    public class EvidenceValidator : AbstractValidator<EvidenceDataDto>
    {
        public EvidenceValidator()
        {
            RuleFor(x => x.Description)
                .NotEmpty()
                .NotNull().MaximumLength(5000)
                .WithMessage("Description cannot be empty");
        }
    }
}
