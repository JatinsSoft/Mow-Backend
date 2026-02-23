using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;

namespace MealsOnWheels.Data.IRepository.Master.Ethnicity
{
    public interface IEthnicityRepository : IMowRepository<MowEthnicity>
    {
        Task<long> CreateOrUpdateEthnicity(EthnicityRequestDataDto entity, CancellationToken ct);
        Task<(IList<EthnicityResponseDataDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct);
        Task<EthnicityResponseDataDto> GetById(RequestIdDto dto, CancellationToken ct);
        Task<bool> DeleteEthnicity(long id, CancellationToken ct);
    }
}
