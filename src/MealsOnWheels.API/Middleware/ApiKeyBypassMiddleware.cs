using MealsOnWheels.API.ActionFilters;
using MealsOnWheels.Shared.Config;
using System.Security.Claims;

namespace MealsOnWheels.API.Middleware
{
    public class ApiKeyBypassMiddleware(RequestDelegate next, ConfigurationOptions configurationOptions)
    {
        private const string ApiKeyHeaderName = "Api-Key";

        public async Task InvokeAsync(HttpContext context)
        {
            var endpoint = context.GetEndpoint();
            var allowApiKeyBypass = endpoint?.Metadata.GetMetadata<AllowApiKeyBypassAttribute>();

            if (allowApiKeyBypass != null && context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
            {
                var apiKey = configurationOptions.Integrations.MowApp.ApiSecret;
                if (apiKey != null && apiKey.Equals(extractedApiKey, StringComparison.Ordinal))
                {
                    // Mark the request as authenticated
                    context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, "APIKeyUser")], "APIKey"));
                }
            }

            await next(context);
        }
    }
}