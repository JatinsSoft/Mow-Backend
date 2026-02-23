using MealsOnWheels.Business.IBusinessServices.Common;
using MealsOnWheels.Shared.Config;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;
using System.Net.Mail;
using System.Net;
using MealsOnWheels.Shared.DTO.MasterData;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Text;
using DinkToPdf;
using DinkToPdf.Contracts;

namespace MealsOnWheels.Business.BusinessServices.Common
{
    public class CommonService(ILogger<CommonService> Logger, ConfigurationOptions configuration, IConverter converter) : ICommonService
    {
        public async Task<ServiceOperationResult<bool>> SendMail(EmailData EmailData, CancellationToken ct)
        {
            try
            {
                SmtpClient SmtpClient = CreateSmtpClient();
                MailMessage MailMessage = BindMailMessage(EmailData);
                if (EmailData.Attachments != null && EmailData.Attachments.Count > 0)
                {
                    foreach (var Attachment in EmailData.Attachments)
                    {
                        MailMessage.Attachments.Add(Attachment);
                    }
                    await SmtpClient.SendMailAsync(MailMessage, ct);
                    return ServiceOperationResult.CreateWithSuccess(true, ResponseMessagesList.EmailSuccess.GetDescription());
                }
                return ServiceOperationResult.CreateWithFailure<bool>(ResponseMessagesList.EmailFailed.GetDescription());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "MethodName:{0}|InnerException:{1}|ErrorMessage:{2}", MethodBase.GetCurrentMethod()?.Name ?? "", ex.InnerException, ex.Message);
                return ServiceOperationResult.CreateWithFailure<bool>(ResponseMessagesList.EmailFailed.GetDescription());
            }
        }
        private SmtpClient CreateSmtpClient()
        {
            if (configuration.Integrations.MowApp.AppUrl.Contains("192.168.10.115") || configuration.Integrations.MowApp.AppUrl.Contains("localhost"))
            {
                return new SmtpClient(configuration.SmtpServerDetails.ServerName)
                {
                    Port = configuration.SmtpServerDetails.Port,
                    Credentials = new NetworkCredential(configuration.SmtpServerDetails.UserName, configuration.SmtpServerDetails.Password),
                    EnableSsl = configuration.SmtpServerDetails.EnableSsl,
                };
            }
            else
            {
                return new SmtpClient(configuration.SmtpServerDetails.ServerName, configuration.SmtpServerDetails.Port)
                {
                    Port = configuration.SmtpServerDetails.Port,
                    EnableSsl = configuration.SmtpServerDetails.EnableSsl,
                };
            }
        }

        private MailMessage BindMailMessage(EmailData EmailData)
        {
            var MailMessage = new MailMessage
            {
                From = new MailAddress(configuration.SmtpServerDetails.UserName ?? "noreply@kpmg.com"),
                Subject = EmailData.Subject,
                Body = EmailData.Body,
                IsBodyHtml = true,
            };
            foreach (string ToMail in EmailData.ToEmailAddress)
            {
                MailMessage.To.Add(ToMail);
            }
            foreach (string ccMail in EmailData!.CCEmailAddress)
            {
                if (!string.IsNullOrEmpty(ccMail)) MailMessage.CC.Add(ccMail);
            }
            return MailMessage;
        }
        public Task<ServiceOperationResult<Attachment>> ConvertToCsvAttachment<TEntity>(List<TEntity> entities, Dictionary<string, string> columnMappings, string fileName)
        {
            try
            {
                var props = typeof(TEntity).GetProperties();
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(",", columnMappings.Keys));
                foreach (var e in entities)
                    sb.AppendLine(string.Join(",", columnMappings.Values.Select(col => props.FirstOrDefault(p => p.Name.Equals(col, StringComparison.OrdinalIgnoreCase))?.GetValue(e)?.ToString()?.Replace(",", " ") ?? "")));

                var stream = new MemoryStream(Encoding.UTF8.GetBytes(sb.ToString()));
                var name = fileName.EndsWith(".csv") ? fileName : $"{fileName}_{DateTime.Now:yyyy_MM_dd}.csv";
                return Task.FromResult(ServiceOperationResult.CreateWithSuccess(new Attachment(stream, name, "text/csv")));
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "MethodName:{0}|InnerException:{1}|ErrorMessage:{2}", MethodBase.GetCurrentMethod()?.Name ?? "", ex.InnerException, ex.Message);
                return Task.FromResult(ServiceOperationResult.CreateWithFailure<Attachment>(ResponseMessagesList.EmailFailed.GetDescription()));
            }
        }

        public byte[] PdfGenerator(string finalHtml, bool isLandscape = false)
        {

            var doc = new HtmlToPdfDocument()

            {

                GlobalSettings = {
            PaperSize = PaperKind.A4,
            Orientation = (isLandscape)? Orientation.Landscape : Orientation.Portrait,
            Margins = new MarginSettings { Top = 2, Bottom = 0, Left = 1, Right = 1 },
            },
            Objects = {
            new ObjectSettings() {
                HtmlContent = finalHtml,
                WebSettings = { DefaultEncoding = "utf-8" }
                    }
            }
            };

            var pdf = converter.Convert(doc);

            return pdf;

        }

        public byte[] PdfGeneratorDriver(string finalHtml, bool isLandscape = false)
        {
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = new GlobalSettings
                {
                    PaperSize = PaperKind.A4,
                    Orientation = isLandscape ? Orientation.Landscape : Orientation.Portrait,
                    Margins = new MarginSettings
                    {
                        Top = 2,
                        Bottom = 15,
                        Left = 1,
                        Right = 4
                    }
                },
                Objects = {
            new ObjectSettings
            {
                HtmlContent = finalHtml,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = new FooterSettings
                {
                    FontSize = 10,
                    Right = "Page [page] of [toPage]",
                    Line = false,
                   Spacing=2,

                }
            }
        }
            };

            var pdf = converter.Convert(doc);
            return pdf;
        }

    }

}
    
