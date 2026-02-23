using MealsOnWheels.Shared.DTO.Referral;

namespace MealsOnWheels.Data.IRepository.Referral
{
    public interface IReferralRepository
    {

        Task<long> CreateOrUpdateReferral(ReferralFormDto entity, CancellationToken ct);
    }
}
