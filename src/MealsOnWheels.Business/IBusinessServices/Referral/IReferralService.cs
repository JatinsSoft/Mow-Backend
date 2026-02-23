using MealsOnWheels.Shared.DTO.Referral;
using MealsOnWheels.Shared.OperationResult;
using System.Text;

namespace MealsOnWheels.Business.IBusinessServices.Referral
{
    public interface IReferralService
    {
        Task<ServiceOperationResult<long>> CreateOrUpdateReferral(ReferralFormDto entity, CancellationToken ct);
        ServiceOperationResult<byte[]?> GeneratePdf(ReferralFormDto formData, CancellationToken ct);
    }
}
