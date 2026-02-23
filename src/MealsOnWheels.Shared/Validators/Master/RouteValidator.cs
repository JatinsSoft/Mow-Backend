using FluentValidation;
using MealsOnWheels.Shared.DTO.MasterData;


namespace MealsOnWheels.Shared.Validators.Master
{
    public class RouteValidator : AbstractValidator<RoutesDto>
    {

        public RouteValidator()
        {
            RuleFor(x => x.RouteName).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Route name is mandatory")
                .NotEmpty().WithMessage("Route Name is mandatory")
                .MaximumLength(128).WithMessage("Route Name cannot be more than 128 characters.");
            RuleFor(x => x.KitchenId).Cascade(CascadeMode.Stop)
                  .NotNull().WithMessage("Please select kitchen")
                  .NotEmpty().WithMessage("Kitchen is mandatory")
                  .WithMessage("Kitchen is mandatory");
            RuleFor(x => x.DriverAssciationId).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Please select driver association")
                .NotEmpty().WithMessage("Driver Association is mandatory")
                .WithMessage("Driver Association is mandatory");
        }
    }
}
