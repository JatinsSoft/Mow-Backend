using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Shared.Config;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.OperationResult;
using System.Net;
using System.Net.Mail;

namespace MealsOnWheels.Business.BusinessServices.Common
{
    public class EmailService : IEmailService
    {
        private readonly SmtpServerInfo _smtpSettings;
        private readonly SmtpClient _smtpClient;

        public EmailService(ConfigurationOptions config)
        {
            _smtpSettings = config.SmtpServerDetails;

            // Initialize the SmtpClient once as a singleton
            if (config.Integrations.MowApp.AppUrl.Contains("192.168.10.115") || config.Integrations.MowApp.AppUrl.Contains("localhost"))
            {
                _smtpClient = new SmtpClient(_smtpSettings.ServerName, _smtpSettings.Port)
                {
                    Port = _smtpSettings.Port, // SMTP port
                    Credentials = new NetworkCredential(_smtpSettings.UserName, _smtpSettings.Password),
                    EnableSsl = _smtpSettings.EnableSsl, // Use SSL/TLS
                };
            }
            else
            {
                _smtpClient = new SmtpClient(_smtpSettings.ServerName, _smtpSettings.Port)
                {
                    Port = _smtpSettings.Port, // SMTP port
                    EnableSsl = _smtpSettings.EnableSsl, // Use SSL/TLS
                };
            }
        }

        public async Task<ServiceOperationResult<string>> SendMail(EmailData emailData, CancellationToken ct)
        {
            var mailMessage = new MailMessage
            {
                From = new MailAddress(_smtpSettings.UserName ?? "noreply@kpmg.com"),
                Subject = emailData.Subject,
                Body = emailData.Body,
                IsBodyHtml = true,
            };

            foreach (string toMail in emailData.ToEmailAddress)
            {
                mailMessage.To.Add(toMail);
            }

            await _smtpClient.SendMailAsync(mailMessage, ct);
            return ServiceOperationResult.CreateWithSuccess("SMTP Server Password is missing in configuration", string.Empty);
        }
    }
}