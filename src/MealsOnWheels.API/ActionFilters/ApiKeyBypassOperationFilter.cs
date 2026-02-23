using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MealsOnWheels.API.ActionFilters
{
    public class ApiKeyBypassOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            //// Check if the endpoint has the [AllowApiKeyBypass] attribute
            var allowApiKeyBypass = context.ApiDescription
            .ActionDescriptor
            .EndpointMetadata
            .OfType<AllowApiKeyBypassAttribute>()
            .Any();

            if (allowApiKeyBypass)
            {
                //// Add API-Key header parameter to the operation
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = "Api-Key",
                    In = ParameterLocation.Header,
                    Required = true, //// Ensure this is required & Set to true if mandatory
                    Description = "API Key for authentication",
                    Schema = new OpenApiSchema
                    {
                        Type = "string"
                    }
                });
            }
        }
    }
}