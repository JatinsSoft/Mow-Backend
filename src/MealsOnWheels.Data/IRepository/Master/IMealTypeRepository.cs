using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.PageSetting.MealType;
using MealsOnWheels.Shared.DTO.Request;



namespace MealsOnWheels.Data.IRepository.Master
{
    public interface IMealTypeRepository : IMowRepository<MowMealType>
    {
        Task<long> CreateOrUpdateMealType(MealTypeRequestDto entity, CancellationToken ct);
        Task<(IList<MealTypeResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct);
        Task<MealTypeResponseDto> GetById(RequestIdDto dto, CancellationToken ct);
        Task<bool> DeleteMealType(long id, CancellationToken ct); // Add this line
    }
}
