using MealsOnWheels.API.ApiUtils;
using MealsOnWheels.Shared.CommonHelper;
using MealsOnWheels.Shared.Config;
using System.Net;

namespace MealsOnWheels.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly bool _stackTraceEnabled;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, ConfigurationOptions configurationOptions)
        {
            _logger = logger;
            _next = next;
            _stackTraceEnabled = configurationOptions.ToggleSettings.DisplayStackTrace;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (AggregateException aex)
            {
                foreach (var innerException in aex.InnerExceptions)
                {
                    HandleExceptionAsync(httpContext, innerException);
                }

                await ReturnFailureResponse(httpContext, aex);
            }
            catch (Exception ex)
            {
                HandleExceptionAsync(httpContext, ex);

                await ReturnFailureResponse(httpContext, ex);
            }
        }

        private void HandleExceptionAsync(HttpContext context, Exception exception)
        {
            string controllerName = string.Empty;
            string actionName = string.Empty;
            string? userEmail = string.Empty;

            if (context != null)
            {
                var userContext = ApiHelper.GetUserContext(context);

                if (userContext != null)
                {
                    userEmail = userContext.Email;
                }

                (controllerName, actionName) = ApiHelper.GetApiEndPointInformation(context);

                _logger.LogError(exception, "Error Occured in MealsOnWheels.Api.Controllers.{ControllerName}-{MethodName} {Exception} |UserEmail:{Email}", controllerName, actionName, MethodHelper.FormatException(exception), userEmail);
            }
            else
            {
                _logger.LogError(exception, "Error Occured in MealsOnWheels.Api.Controllers.{ControllerName}-{MethodName} {Exception} |UserEmail:{Email}", controllerName, actionName, MethodHelper.FormatException(exception), userEmail);
            }
        }

        private async Task ReturnFailureResponse(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            string? stackTrace = _stackTraceEnabled ? exception.StackTrace : string.Empty;

            await context.Response.WriteAsync(ApiHelper.ConstructHttpResponse(context.Response.StatusCode, exception.Message, stackTrace));
        }
    }
}