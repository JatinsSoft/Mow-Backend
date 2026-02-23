using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;

namespace MealsOnWheels.Data.IRepository.Master
{
    public interface IDhbRepository : IMowRepository<MowDhb>
    {
        // add or edit DHB record repo
        Task<long> CreateOrUpdateDhb(DhbRequestDto entity, CancellationToken ct);
        Task<(IList<DhbResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct);

        Task<DhbResponseDto> GetById(RequestIdDto dto, CancellationToken ct);
        Task<bool> DeactivateDhb(long id, CancellationToken ct); // Add this line

        // New method to get the maximum DhbId
        Task<long> GetMaxDhbIdAsync(CancellationToken ct);
    }
}
