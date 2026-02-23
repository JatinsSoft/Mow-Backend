using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;




namespace MealsOnWheels.Data.IRepository.Master
{
    public interface IReferrerRepository : IMowRepository<MowReferralSource>
    {
        // Define any additional methods specific to Referrer

        Task<long> CreateOrUpdateReferrer(ReferrerDto entity, CancellationToken ct);
        Task<MowReferralSource> GetById(RequestIdDto dto, CancellationToken ct);
        Task DeactivateReferrer(long id, CancellationToken ct); // Add this line
        Task<List<MowReferralSource>> GetAllReferrersByStatus(string isActive, CancellationToken ct); // Add this line
        Task<(IList<ReferrerResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct);
        Task<long> GetMaxReferralIdAsync(CancellationToken ct);

    }
}
