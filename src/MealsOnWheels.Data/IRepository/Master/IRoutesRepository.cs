using MealsOnWheels.Data.Entities.Master;
using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Data.IRepository.Master
{
    
    public interface IRoutesRepository : IMowRepository<MowRoute>
    {
        // add or edit Routes record repo
        Task<long> CreateOrUpdateRoute(RoutesDto entity, CancellationToken ct);
        Task<(IList<RoutesResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct);
        Task<RoutesResponseDto> GetById(RequestIdDto dto, CancellationToken ct);
        Task<bool> DeactivateRoute(long id, CancellationToken ct); 

    }
}
