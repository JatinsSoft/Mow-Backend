using Azure.Core;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using FluentValidation;
using FluentValidation.AspNetCore;
using MealsOnWheels.API.ActionFilters;
using MealsOnWheels.Business.BusinessServices;
using MealsOnWheels.Business.BusinessServices.Client;
using MealsOnWheels.Business.BusinessServices.ClientSequence;
using MealsOnWheels.Business.BusinessServices.Common;
using MealsOnWheels.Business.BusinessServices.CronJob;
using MealsOnWheels.Business.BusinessServices.Dashboard;
using MealsOnWheels.Business.BusinessServices.Master;
using MealsOnWheels.Business.BusinessServices.Master.Ethnicity;
using MealsOnWheels.Business.BusinessServices.Master.MealPrice;
using MealsOnWheels.Business.BusinessServices.Master.SpecialInstruction;
<<<<<<< HEAD
using MealsOnWheels.Business.BusinessServices.Referral;
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
using MealsOnWheels.Business.BusinessServices.Report;
using MealsOnWheels.Business.BusinessServices.UserManagement;
using MealsOnWheels.Business.IBusinessServices;
using MealsOnWheels.Business.IBusinessServices.Client;
using MealsOnWheels.Business.IBusinessServices.ClientSequence;
using MealsOnWheels.Business.IBusinessServices.Common;
using MealsOnWheels.Business.IBusinessServices.CronJob;
using MealsOnWheels.Business.IBusinessServices.Dashboard;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Business.IBusinessServices.Master.Ethnicity;
using MealsOnWheels.Business.IBusinessServices.Master.MealPrice;
using MealsOnWheels.Business.IBusinessServices.Master.SpecialInstruction;
<<<<<<< HEAD
using MealsOnWheels.Business.IBusinessServices.Referral;
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
using MealsOnWheels.Business.IBusinessServices.Report;
using MealsOnWheels.Business.IBusinessServices.Report.Client;
using MealsOnWheels.Business.IBusinessServices.UserManagement;
using MealsOnWheels.Business.Mappers;
using MealsOnWheels.Business.Services.Report.Client;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.Extensions;
using MealsOnWheels.Data.IRepository.Client;
using MealsOnWheels.Data.IRepository.CronJob;
using MealsOnWheels.Data.IRepository.Dashboard;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.IRepository.Master.Ethnicity;
using MealsOnWheels.Data.IRepository.Master.SpecialInstruction;
using MealsOnWheels.Data.IRepository.PageSetting.MealPrice;
<<<<<<< HEAD
using MealsOnWheels.Data.IRepository.Referral;
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
using MealsOnWheels.Data.IRepository.Report;
using MealsOnWheels.Data.IRepository.Report.Client;
using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Repository;
using MealsOnWheels.Data.Repository.Client;
using MealsOnWheels.Data.Repository.ClientSequence;
using MealsOnWheels.Data.Repository.CronJob;
using MealsOnWheels.Data.Repository.Dashboard;
using MealsOnWheels.Data.Repository.master;
using MealsOnWheels.Data.Repository.Master;
using MealsOnWheels.Data.Repository.Master.Ethnicity;
using MealsOnWheels.Data.Repository.Master.SpecialInstruction;
using MealsOnWheels.Data.Repository.PageSetting.MealPrice;
using MealsOnWheels.Data.Repository.PageSetting.MealType;
<<<<<<< HEAD
using MealsOnWheels.Data.Repository.Referral;
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
using MealsOnWheels.Data.Repository.Report;
using MealsOnWheels.Data.Repository.Report.Client;
using MealsOnWheels.Data.Repository.UserManagement;
using MealsOnWheels.Shared.CommonHelper;
using MealsOnWheels.Shared.Config;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.MainData;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.MasterData.SpecialInstruction;
using MealsOnWheels.Shared.DTO.PageSetting.MealPrice;
using MealsOnWheels.Shared.DTO.PageSetting.MealType;
<<<<<<< HEAD
using MealsOnWheels.Shared.DTO.Referral;
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
using MealsOnWheels.Shared.DTO.UserManagement;
using MealsOnWheels.Shared.Validators;
using MealsOnWheels.Shared.Validators.Master;
using MealsOnWheels.Shared.Validators.Master.Client;
using MealsOnWheels.Shared.Validators.Master.Ethnicity;
using MealsOnWheels.Shared.Validators.Master.MealPrice;
using MealsOnWheels.Shared.Validators.Master.SpecialInstructor;
<<<<<<< HEAD
using MealsOnWheels.Shared.Validators.Referral;
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
using MealsOnWheels.Shared.Validators.Schedular;
using Microsoft.EntityFrameworkCore;
using NLog;
using DinkToPdf.Contracts;
using DinkToPdf;
namespace MealsOnWheels.API.DI
{
    public static class DependancyInjector
    {
        public static async Task RegisterServices(IServiceCollection services, 
            ConfigurationOptions config, 
            IWebHostEnvironment hostEnvironment, 
            Logger logger)
        {
            RegisterBusinessServices(services);
            RegisterRepositories(services);
            RegisterModelValidators(services);
            RegisterMappers(services);
            RegisterEmailService(services);
            RegisterFiltersService(services);
            services.AddSingleton<IConverter, SynchronizedConverter>(provider => new SynchronizedConverter(new PdfTools()));

<<<<<<< HEAD
            using var serviceProvider = services.BuildServiceProvider();
            var iconfiguration = serviceProvider.GetRequiredService<IConfiguration>();

=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
            if (hostEnvironment.IsProduction())
            {
                   
                  await UseKeyVaultToFetchSensitiveInformation(services, config, logger);
            }
            else
            {
<<<<<<< HEAD
                UseAppSettingsToFetchSensitiveInformation(services, config, iconfiguration);
=======
                UseAppSettingsToFetchSensitiveInformation(services, config);
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
            }

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<IUserContextService, UserContextService>();
        }

        private static void RegisterBusinessServices(IServiceCollection services)
        {
            services.AddScoped<IDataProtection, DataProtection>();
            services.AddScoped<ICommonService, CommonService>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IDhbService, DhbService>();
            services.AddScoped<IReferrerService, ReferrerService>();
            services.AddScoped<IKitchenDetailsService, KitchenDetailsService>();
            services.AddScoped<IExitReasonsService, ExitReasonsService>();
            services.AddScoped<IRoutesService, RoutesService>();
            services.AddScoped<IDriverAssociationService, DriverAssociationService>();
            services.AddScoped<IMealPriceService, MealPriceService>();
            services.AddScoped<IMealTypeService, MealTypeService>();
            services.AddScoped<ICityService , CityService>();
            services.AddScoped<IEthnicityService, EthnicityService>();
            services.AddScoped<ISpecialInstructionService, SpecialInstructionService>();
            services.AddScoped<IClientSequenceService, ClientSequenceService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IExceptionService, ExceptionService>();
            services.AddScoped<ICallLogsService, CallLogsService>();
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<IMowUserService, MowUserService>();
            services.AddScoped<IClientReportService, ClientReportService>();
            
            services.AddScoped<ICronJobServices, CronJobServices>();
<<<<<<< HEAD
            services.AddScoped<IReferralService, ReferralService>();
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89

        }

        private static void RegisterRepositories(IServiceCollection services)
        {
            services.AddScoped<ILoginRepository, LoginRepository>();
            services.AddScoped<IReportRepository, ReportRepository>();
            services.AddScoped<IKitchenDetailsRepository, KitchenDetailsRepository>();
            services.AddScoped<IExitReasonsRepository, ExitReasonsRepository>();
            services.AddScoped<IDhbRepository, DhbRepository>();
            services.AddScoped<IReferrerRepository, ReferrerRepository>();
            services.AddScoped<IRoutesRepository, RoutesRepository>();
            services.AddScoped<IDriverAssociationRepository, DriverAssociationRepository>();
            services.AddScoped(typeof(IMowRepository<>), typeof(MowRepository<>));
            services.AddScoped<IMealPriceRepository, MealPriceRepository>();
            services.AddScoped<IMealTypeRepository, MealTypeRepository>();
            services.AddScoped<ICityRepository, CityRepository>();
            services.AddScoped<IEthnicityRepository, EthnicityRepository>();
            services.AddScoped<ISpecialInstructionRepository, SpecialInstructionRepository>();
            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<IClientSequenceRepository, ClientSequenceRepository>();
            services.AddScoped<IDashboardRepository, DashboardRepository>();
            services.AddScoped<IExceptionRepository, ExceptionRepository>();
            services.AddScoped<IMowUserRepository, MowUserRepository>();
            services.AddScoped<ICallLogsRepository, CallLogsRepository>();
            services.AddScoped<IClientReportRepository, ClientReportRepository>();
            services.AddScoped<ICronJobRepository, CronJobRepository>();
<<<<<<< HEAD
            services.AddScoped<IReferralRepository, ReferralRepository>();
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        }
        private static void RegisterModelValidators(IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation();
            services.AddFluentValidationClientsideAdapters();
            services.AddScoped<IValidator<DataRequestDto>, DataRequestDtoValidator>();
            services.AddScoped<IValidator<EvidenceDataDto>, EvidenceValidator>();
            services.AddScoped<IValidator<EmailData>, EmailDataValidator>();
            services.AddScoped<IValidator<DhbRequestDto>, DhbValidators>();
            services.AddScoped<IValidator<KitchenDataDto>, KitchenValidator>();
            services.AddScoped<IValidator<ExitReasonsDto>, ExitReasonsValidator>();
            services.AddScoped<IValidator<UserDetailDto>, UserManagementValidator>();
            services.AddScoped<IValidator<MealPriceRequestDto>, MealPriceRequestDtoValidator>();
            services.AddScoped<IValidator<MealTypeRequestDto>, MealTypeRequestDtoValidator>();
            services.AddScoped<IValidator<EthnicityRequestDataDto>, EthnicityValidator>();
            services.AddScoped<IValidator<SpecialInstructionRequestDto>, SpecialInstructorValidator>();
            services.AddScoped<IValidator<MealSubscriptionItemDto>, SmartqSubscriptionItemValidator>();
            services.AddScoped<IValidator<DriverAssociationDto>, DriverAssociationValidator>();
            services.AddScoped<IValidator<ClientDetailRequestDto>, ClientBasicDetailValidator>();
            services.AddScoped<IValidator<RoutesDto>, RouteValidator>();
<<<<<<< HEAD
            services.AddScoped<IValidator<ReferralFormDto>, ReferralFormValidator>();
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
     
        }
        private static void RegisterMappers(IServiceCollection services)
        {
            services.AddAutoMapper(typeof(MappingProfile).Assembly);
        }

        private static void RegisterEmailService(IServiceCollection services)
        {
            services.AddSingleton<IEmailService, EmailService>();
        }

        private static void RegisterFiltersService(IServiceCollection services)
        {
            services.AddControllers(options => options.Filters.Add(new ModelStateFilter())).AddNewtonsoftJson();
        }

<<<<<<< HEAD
        private static void UseAppSettingsToFetchSensitiveInformation(IServiceCollection services, ConfigurationOptions config, IConfiguration configuration)
        {
            
            var connectionString = configuration.GetConnectionString("DatabaseConnection");
            
            services.AddDbContext<MowContext>(option =>
            {
                option.UseMySQL(connectionString!, mySqlOptions =>
=======
        private static void UseAppSettingsToFetchSensitiveInformation(IServiceCollection services, ConfigurationOptions config)
        {


            services.AddDbContext<MowContext>(option =>
            {
                option.UseMySQL(config.ConnectionStrings.DatabaseConnection, mySqlOptions =>
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                {
                    mySqlOptions.CommandTimeout(config.DatabaseOptions.CommandTimeout);
                })
                    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });
            services.AddDataProtection();
        }

        private static async Task UseKeyVaultToFetchSensitiveInformation(IServiceCollection services, ConfigurationOptions config, Logger logger)
        {
            var client = GetKeyVaultSecretClient(MethodHelper.Unzip(config.KeyVault.KeyVaultURL));

            var dbConnectionString = await GetSecretValueAsync(client, "MowContext", logger);

            var smtpSettings = MethodHelper.FromJsonStringToObject<SmtpServerInfo>(await GetSecretValueAsync(client, "EmailContext",logger));

            if (smtpSettings != null)
            {
                config.SmtpServerDetails = smtpSettings;
            }
            services.AddDbContext<MowContext>(option =>
            {
                option.UseMySQL(dbConnectionString, mySqlOptions =>
                {
                    mySqlOptions.CommandTimeout(config.DatabaseOptions.CommandTimeout); 
                })
                    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });
            services.AddDataProtection();
            UpdateNLogConfig(client.GetSecret("NlogStorage").Value.Value.ToString());
            var jwtKey = await GetSecretValueAsync(client, "JwtKey", logger);
            var apiKey = await GetSecretValueAsync(client, "ApiKey", logger);
            
            if(!String.IsNullOrEmpty(jwtKey))
                config.JwtAuthOpt.JwtKey = jwtKey;
            
            if (!String.IsNullOrEmpty(apiKey))
                config.Integrations.MowApp.ApiSecret = apiKey;
            

        }

        private static SecretClient GetKeyVaultSecretClient(string keyVaultURL)
        {
            SecretClientOptions options = new SecretClientOptions()
            {
                Retry =
                {
                 Delay= TimeSpan.FromSeconds(2),
                 MaxDelay = TimeSpan.FromSeconds(16),
                 MaxRetries = 5,
                 Mode = RetryMode.Exponential
                 }
            };

            return new SecretClient(new Uri(keyVaultURL), new DefaultAzureCredential(), options);
        }

        private static async Task<string> GetSecretValueAsync(SecretClient client, string secretName, Logger logger)
        {
            try
            {
                KeyVaultSecret secret = await client.GetSecretAsync(secretName);

                return secret.Value;
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"Error retrieving secret {secretName} from Key Vault.");

            }
            return string.Empty;
        }

        private static void UpdateNLogConfig(string blobConnectionString)
        {
            GlobalDiagnosticsContext.Set("StorageConnectionString", blobConnectionString);
            LogManager.Setup().LoadConfigurationFromFile("nlog.config").ReloadConfiguration();
        }

    }
}