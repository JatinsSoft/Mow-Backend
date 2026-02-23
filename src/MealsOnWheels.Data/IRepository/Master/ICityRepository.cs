using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.PageSetting.MealType;
using MealsOnWheels.Shared.DTO.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace MealsOnWheels.Data.IRepository.Master
{
    public interface ICityRepository : IMowRepository<MowCity>
    {
        Task<long> CreateOrUpdateCity(CityRequestDto entity, CancellationToken ct);
        Task<(IList<CityResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct);
        Task<CityResponseDto> GetById(RequestIdDto dto, CancellationToken ct);
        Task<bool> DeleteCity(long id, CancellationToken ct);
    }
}
