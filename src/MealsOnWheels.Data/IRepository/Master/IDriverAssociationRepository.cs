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
  
    public interface IDriverAssociationRepository : IMowRepository<MowDriverAssociation>
    {
        // add or edit Routes record repo
        Task<long> CreateOrUpdateDriverAssociation(DriverAssociationDto entity, CancellationToken ct);
        Task<(IList<DriverAssociationResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct);

        Task<DriverAssociationResponseDto> GetById(RequestIdDto dto, CancellationToken ct);
        Task<bool> DeactivateDriverAssociation(long id, CancellationToken ct);


    }
}
