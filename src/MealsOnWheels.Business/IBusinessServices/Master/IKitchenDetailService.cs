using MealsOnWheels.Shared.DTO.MainData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.OperationResult;
using MealsOnWheels.Shared.DTO.MasterData;
namespace MealsOnWheels.Business.IBusinessServices.Master
{
    public interface IKitchenDetailsService
    {
        Task<ServiceOperationResult<List<KitchenDataDto>>> GetAllKitchenDetails(CancellationToken ct);
        Task<ServiceOperationResult<List<KitchenDataDto>>> GetAllKitchenDetailsforReport(CancellationToken ct);
        Task<ServiceOperationResult<List<KitchenDataDto>>> GetAllKitchenDetailClient(CancellationToken ct);
        Task<ServiceOperationResult<KitchenDataDto>> GetKitchenDetailsById(long id, CancellationToken ct);
        Task<ServiceOperationResult<int>> SaveKitchenDetails(KitchenDataDto? kitchenDataDto, CancellationToken ct);
        Task<ServiceOperationResult<int>> UpdateKitchenDetails(KitchenDataDto? kitchenDataDto, CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<KitchenDataDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeactivateKitchen(long id, CancellationToken ct);
        Task<ServiceOperationResult<List<KitchenDataDto>>> GetKitchens(CancellationToken ct);

    }
}
