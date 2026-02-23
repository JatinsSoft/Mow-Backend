using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.UserManagement;
namespace MealsOnWheels.Data.IRepository.UserManagement
{
    public interface IMowUserRepository : IMowRepository<SystemUser>
    {
        Task<UserDetailDto> GetUserDataById(RequestIdDto data, CancellationToken ct);
        Task<long> CreateNewUser(UserDetailDto userRequestDataDto, CancellationToken ct);
        Task<int> UpdateUserData(UserDetailDto userData, CancellationToken ct);
        Task<(IList<UserDetailDto>, PaginationInformation)> GetFilteredUsers(PaginationRequest paginationRequestDto, bool isActive, string search, CancellationToken ct);
        Task<bool> DeactivateUserData(long id, CancellationToken ct);
        Task<List<RoleDto>> GetRolesAsync(CancellationToken ct);
        Task<RoleModulePermissionDto> GetModulePermissionByRole(RoleModulePermissionRequestDto RoleModulePermission, CancellationToken ct);
    }
}
