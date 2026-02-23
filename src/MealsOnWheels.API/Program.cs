using MealsOnWheels.API.ActionFilters;
using MealsOnWheels.API.ApiUtils;
using MealsOnWheels.API.DI;
using MealsOnWheels.API.Middleware;
using MealsOnWheels.Shared.Config;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using NLog;
using NLog.Web;

var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Debug("meals on wheels init main");

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
    ConfigurationOptions config = builder.Configuration.Get<ConfigurationOptions>() ?? new ConfigurationOptions();
    builder.Configuration.AddUserSecrets<Program>(optional: true);
    builder.Services.AddCors(o => o.AddPolicy("MyPolicy", builder =>
    {
        builder.WithOrigins(config.CorsAllowedOrigins.Allowed.Split(','))
         .SetIsOriginAllowedToAllowWildcardSubdomains()
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()
        .WithExposedHeaders("*");
    }));

    await DependancyInjector.RegisterServices(builder.Services, config, builder.Environment, logger);

    builder.Services.AddSingleton(config);

    builder.Logging.ClearProviders();
    builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
    builder.Host.UseNLog();

    builder.Services.AddEndpointsApiExplorer();

    ////TODO: IMPROVE SWAGGER INTEGRATION FOR MULTIPLE VERSION AND UPDATE AUTHORIZATION IF REQUIRED.
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "MealsOnWheels API",
            Version = "v1"
        });

        // Registering the operation filter to add API-Key for endpoints with [AllowApiKeyBypass]
        options.OperationFilter<ApiKeyBypassOperationFilter>();

        // Added Bearer token security definition as needed for other APIs
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter 'Bearer' followed by your JWT token"
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });

        options.MapType<TimeSpan>(() => new OpenApiSchema
        {
            Type = "string",
            Example = new OpenApiString("00:00:00")
        });
    });
   
    ApiHelper.RegisterJwtAuthentication(builder.Services, config);
    
    var app = builder.Build();

   
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseMiddleware<ApiKeyBypassMiddleware>();
    app.UseMiddleware<SecurityHeadersMiddleware>();
    app.UseMiddleware<DecodeUrlMiddleware>();
    app.UseMiddleware<ExceptionMiddleware>();

    app.UseAuthentication();
    app.UseAuthorization();
    app.UseMiddleware<ModifyRequestMiddleware>();

    app.MapControllers();

    await app.RunAsync();
}
catch (Exception ex)
{
    logger.Error(ex, $"Stopped program because of exception: {ex.Message}");
}
finally
{
    LogManager.Shutdown();
}