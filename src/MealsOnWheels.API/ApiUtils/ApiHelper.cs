using MealsOnWheels.Shared.CommonHelper;
using MealsOnWheels.Shared.Config;
using MealsOnWheels.Shared.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json;

namespace MealsOnWheels.API.ApiUtils
{
    public static class ApiHelper
    {
        internal static TheaderType? GetHeaderValue<TheaderType>(string headerKey, HttpContext httpContext) where TheaderType : class
        {
            if (!string.IsNullOrEmpty(httpContext.Request.Headers[headerKey]))
            {
                string? headerValue = httpContext.Request.Headers[headerKey];

                if (string.IsNullOrEmpty(headerValue))
                {
                    return default;
                }
                TheaderType? convertedValue = headerValue.Convert<TheaderType>();

                if (convertedValue != null)
                {
                    return convertedValue;
                }
            }

            return default;
        }

        internal static string GetAuthorizationToken(HttpContext context)
        {
            return context.Request.Headers[AppConstants.ApiHeaders.Authorization].ToString();
        }

        internal static JwtSecurityToken ReadJwtToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();

            return (JwtSecurityToken)handler.ReadToken(token);
        }

        internal static string ConstructHttpResponse(int statusCode, string message, string? additionalInformation = $"")
        {
            return JsonSerializer.Serialize(new ErrorDetails()
            {
                StatusCode = statusCode,
                Message = message,
                ApiException = additionalInformation,
            });
        }

        internal static string GetIpAddress(HttpContext httpContext)
        {
            return httpContext.Request.Headers["X-Forwarded-For"].ToString() ?? string.Empty;
        }

        internal static (string controllerName, string actionMethod) GetApiEndPointInformation(HttpContext context)
        {
            var controllerActionDescriptor = context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();

            if (controllerActionDescriptor != null)
            {
                return (controllerActionDescriptor.ControllerName, controllerActionDescriptor.ActionName);
            }

            return (string.Empty, string.Empty);
        }

        internal static UserContext GetUserContext(HttpContext httpContext)
        {
            var zippedUserContext = GetHeaderValue<string>(AppConstants.ApiHeaders.UserId, httpContext);

            if (!string.IsNullOrEmpty(zippedUserContext))
            {
                var unZippedUserContext = MethodHelper.FromJsonStringToObject<UserContext>(MethodHelper.Unzip(zippedUserContext));

                if (unZippedUserContext != null)
                {
                    return unZippedUserContext;
                }
            }

            return new UserContext();
        }

        internal static void RegisterJwtAuthentication(IServiceCollection services, ConfigurationOptions config)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = config.JwtAuthOpt.JwtIssuer,
                    ValidateAudience = true,
                    ValidAudience = config.JwtAuthOpt.JwtAudience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.JwtAuthOpt.JwtKey))
                };
            });
        }
    }

    internal class ErrorDetails
    {
        public int? StatusCode { get; set; }
        public string? Message { get; set; }
        public string? ApiException { get; set; }
    }
}
