

namespace MealsOnWheels.Shared.Config
{
    public class ConfigurationOptions
    {
        public ConnectionStrings ConnectionStrings { get; set; } = new ConnectionStrings();
        public Integrations Integrations { get; set; } = new Integrations();
        public ToggleSettings ToggleSettings { get; set; } = new ToggleSettings();
        public DataProtections DataProtections { get; set; } = new DataProtections();
        public CorsAllowedOrigins CorsAllowedOrigins { get; set; } = new CorsAllowedOrigins();
        public AuditLogs AuditLogs { get; set; } = new AuditLogs();
        public FilDetails FilDetails { get; set; } = new FilDetails();
        public JwtAuth JwtAuthOpt { get; set; } = new JwtAuth();
        public PasswordPolicy PasswordPolicy { get; set; } = new PasswordPolicy();
        public OtpSetting OTPSetting { get; set; } = new OtpSetting();
        public SmtpServerInfo SmtpServerDetails { get; set; } = new SmtpServerInfo();
        public JobSchedules JobSchedules { get; set; } = new JobSchedules();
        public string ApplicationUrl { get; set; } = null!;
        public TestResult TestResult { get; set; } = new TestResult();

        public CompanyInfo CompanyInfo { get; set; } = new CompanyInfo();

        public KeyVault KeyVault { get; set; } = new KeyVault();
        public DatabaseOptions DatabaseOptions { get; set; } = new DatabaseOptions();
    }

    public class ConnectionStrings
    {
        public string DatabaseConnection { get; set; } = string.Empty;
    }

    public class CorsAllowedOrigins
    {
        public string Allowed { get; set; } = string.Empty;
    }

    public class ToggleSettings
    {
        public bool DisplayStackTrace { get; set; } = false;
    }

    public class Integrations
    {
        public MowApp MowApp { get; set; } = new MowApp();
    }

    public class DataProtections
    {
        public string Purpose { get; set; } = string.Empty;
    }

    public class AuditLogs
    {
        public bool AuditLogEnable { get; set; }
    }

    public abstract class BaseApiSettings
    {
        public string? ApiClient { get; set; }
        public string? ApiSecret { get; set; }
        public string? Url { get; set; }
    }

    public class JwtAuth
    {
        public string JwtKey { get; set; } = string.Empty;
        public string JwtIssuer { get; set; } = string.Empty;
        public string JwtAudience { get; set; } = string.Empty;
        public string JwtExpireInMinutes { get; set; } = string.Empty;
        public string JwtRefreshTokenExpiryDays { get; set; } = string.Empty;
     }

    public class LdapConfig
    {
        public string LDAPServer { get; set; } = string.Empty;
        public string LDAPUser { get; set; } = string.Empty;
        public string LDAPPassword { get; set; } = string.Empty;
        public string LDAPSearchBase { get; set; } = string.Empty;
        public string LDAPSearchFilter { get; set; } = string.Empty;
        public string LDAPSearchOnlyAccountFilter { get; set; } = string.Empty;
        public string LDAPProperties { get; set; } = string.Empty;
    }

    public class PasswordPolicy
    {
        public string PasswordValidCheckRegex { get; set; } = null!;
        public int MinLength { get; set; } = 0;
        public int MaxLength { get; set; } = 0;
        public bool RequireDigit { get; set; } = false;
        public bool RequireLowercase { get; set; } = false;
        public bool RequireUppercase { get; set; } = false;
        public bool RequireNonAlphanumeric { get; set; } = false;
        public int RequiredSpecialChars { get; set; } = 0;
        public int MinimumAge { get; set; } = 0;
        public int MaximumAge { get; set; } = 0;
        public int LastPasswordHistory { get; set; } = 0;
        public bool LockoutEnabled { get; set; } = false;
        public int LockoutAfter { get; set; } = 0;
        public int LockoutDuration { get; set; } = 0;
        public int LockoutCountReset { get; set; } = 0;
    }

    public class MowApp
    {
        public string AppUrl { get; set; } = null!;
        public string ResetPageUrl { get; set; } = null!;
        public string ApiSecret { get; set; } = null!;
        public int LinkExpiryIn { get; set; } = 0;
    }

    public class OtpSetting
    {
        public int MaxOtpLength { get; set; } = 0!;
        public int OtpLength { get; set; } = 0!;
        public int OtpExpiryTime { get; set; } = 0!;
    }

    public class SmtpServerInfo
    {
        public string? ServerName { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public int Port { get; set; }
        public bool EnableSsl { get; set; }
    }

    public class FilDetails
    {
        public string? TemplateFilePath { get; set; }
        public string? TemplateFileName { get; set; }
    }

    public class JobSchedules
    {
        public string? NotificationJobTime { get; set; }
        public string? EscalationAndReminderJobTime { get; set; }
    }

    public class TestResult
    {
        public int Period { get; set; }
    }
    public class CompanyInfo
    {
        public string? CompanyName { get; set; }
        public string? CompanyWebSite { get; set; }
        public string? SupportContactInformation { get; set; }

    }

    public class KeyVault
    {
        public string KeyVaultURL { get; set; } = string.Empty;
    }

    public class DatabaseOptions
    {
        public int CommandTimeout { get; set; } // Default fallback
    }

}