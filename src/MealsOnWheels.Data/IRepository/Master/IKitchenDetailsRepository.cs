using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
namespace MealsOnWheels.Data.IRepository.Master
{
    public interface IKitchenDetailsRepository : IMowRepository<MowKitchen>
    {
        Task<MowKitchen?> GetKitchenWiseDetailList(long kitchenId, CancellationToken ct);
        Task<int> SaveNewKitchen(MowKitchen kitchen, CancellationToken ct);
        Task<int> UpdateKitchenDetailsList(MowKitchen entity, CancellationToken ct);
        Task<int> UpdateCityAndDhbData(MowKitchen kitchen, CancellationToken ct);
        Task<(IList<MowKitchen>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct);
        Task<bool> DeactivateKitchen(long id, CancellationToken ct);
    }
}
