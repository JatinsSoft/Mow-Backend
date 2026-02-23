using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.OperationResult;

namespace MealsOnWheels.Business.IBusinessServices.Master
{
    public interface IEmailService
    {
        public Task<ServiceOperationResult<string>> SendMail(EmailData emailData, CancellationToken ct);
    }
}
