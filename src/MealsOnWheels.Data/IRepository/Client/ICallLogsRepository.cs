using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.Request;


namespace MealsOnWheels.Data.IRepository.Client
{
    public interface ICallLogsRepository : IMowRepository<MowCallLog>
    {
        Task<long> AddCallLog(CallLogRequestDto callLog, CancellationToken ct);
        Task<List<CallLogDto>> GetCallLogsByClientId(RequestIdDto idDto, CancellationToken ct);
        Task<(IList<CallLogDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive,
                        string? search, string? craetedDate, string? endDate, long craetedBy, CancellationToken ct);
        Task<bool> DeleteCallLog(DeleteCallLogDto id, CancellationToken ct);

    }
}
