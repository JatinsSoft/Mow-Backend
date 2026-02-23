using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace MealsOnWheels.API.ActionFilters
{
    public class ModelStateFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // This method is intentionally left empty because no action is needed after the action method executes.
            // If any post-processing logic is required in the future, it can be added here.
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                string errors = string.Join('\n', context.ModelState.Values.Where(v => v.Errors.Count > 0).SelectMany(v => v.Errors).Select(v => v.ErrorMessage));

                context.Result = new BadRequestObjectResult(errors);
            }
        }
    }
}