using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.PageSetting.MealPrice;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;


namespace MealsOnWheels.Business.IBusinessServices.Master.MealPrice
{
    public interface IMealPriceService
    {
<<<<<<< HEAD
        Task<ServiceOperationResult<List<MowMealPriceNew>>> GetDataAsync(CancellationToken ct);
=======
        Task<ServiceOperationResult<List<MowMealPrice>>> GetDataAsync(CancellationToken ct);
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        Task<ServiceOperationResult<long>> CreateOrUpdateMealPrice(MealPriceRequestDto entity, CancellationToken ct);
        Task<ServiceOperationResult<MealPriceResponseDto>> MealPriceDetailById(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<MealPriceResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeleteMealPrice(long id, CancellationToken ct); // Add this line
    }
}
