using DocumentFormat.OpenXml.Spreadsheet;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.OperationResult;
using System.Net.Mail;
namespace MealsOnWheels.Business.IBusinessServices.Common
{
    public interface ICommonService
    {
        Task<ServiceOperationResult<bool>> SendMail(EmailData EmailData, CancellationToken ct);
        Task<ServiceOperationResult<Attachment>> ConvertToCsvAttachment<TEntity>(List<TEntity> entities, Dictionary<string, string> columnMappings, string fileName);
        byte[] PdfGenerator(string finalHtml, bool isLandscape = false);
        byte[] PdfGeneratorDriver(string finalHtml, bool isLandscape = false);
    }
}