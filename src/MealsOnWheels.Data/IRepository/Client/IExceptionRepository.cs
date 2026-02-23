using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Client.Exception;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.Data.IRepository.Client
{
    public interface IExceptionRepository : IMowRepository<SmartqException>
    {
        Task<long> CreateOrUpdateException(ExceptionResquestDto entity, CancellationToken ct);
        Task<IList<ExceptionResponseDto>> GetExceptionsByClientId(RequestIdDto clientId, CancellationToken ct);
        Task<ExceptionResquestDto> GetExceptionsById(RequestIdDto Id, CancellationToken ct);
        Task<(IList<ExceptionResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, string? search,
                string? startDate, string? endDate, long clientId, CancellationToken ct);
        Task<bool> DeleteExceptions(ExceptionDeleteDto deleteDto, CancellationToken ct);
        Task<KitchenRouteDto> GetKitchenRoute(RequestIdDto id, CancellationToken ct);
    }
}
