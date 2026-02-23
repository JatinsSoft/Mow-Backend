using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.PageSetting.MealType;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;


namespace MealsOnWheels.Business.IBusinessServices.Master
{
    public interface IMealTypeService
    {
        Task<ServiceOperationResult<List<MowMealType>>> GetDataAsync(CancellationToken ct);
        Task<ServiceOperationResult<long>> CreateOrUpdateMealType(MealTypeRequestDto entity, CancellationToken ct);
        Task<ServiceOperationResult<MealTypeResponseDto>> MealTypeDetailById(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<MealTypeResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeleteMealType(long id, CancellationToken ct); 
    }
}
