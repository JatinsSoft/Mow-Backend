
using FluentValidation;
using MealsOnWheels.Shared.DTO.MasterData;

namespace MealsOnWheels.Shared.Validators.Master.Ethnicity
{
    public class EthnicityValidator : AbstractValidator<EthnicityRequestDataDto>
    {
        public EthnicityValidator() {
            RuleFor(x => x.Name).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Ethnicity name is mandatory")
                .NotEmpty().WithMessage("Ethnicity Name is mandatory")
                .MaximumLength(128).WithMessage("Ethnicity Name cannot be more than 128 characters.");
        }
    }
}
