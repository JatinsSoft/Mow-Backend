using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.PageSetting.MealPrice;
using MealsOnWheels.Shared.DTO.Request;

namespace MealsOnWheels.Data.IRepository.PageSetting.MealPrice
{
<<<<<<< HEAD
    public interface IMealPriceRepository : IMowRepository<MowMealPriceNew>
=======
    public interface IMealPriceRepository : IMowRepository<MowMealPrice>
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
    {
        Task<long> CreateOrUpdateMealPrice(MealPriceRequestDto entity, CancellationToken ct);
        Task<(IList<MealPriceResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct);
        Task<MealPriceResponseDto> GetById(RequestIdDto dto, CancellationToken ct);
        Task<bool> DeleteMealPrice(long id, CancellationToken ct); // Add this line
    }
}
