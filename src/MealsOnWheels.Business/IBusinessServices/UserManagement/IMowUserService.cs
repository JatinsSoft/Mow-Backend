using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.UserManagement;
using MealsOnWheels.Shared.OperationResult;
using MealsOnWheels.Shared.DTO.Pagination;
namespace MealsOnWheels.Business.IBusinessServices.UserManagement
{
    public interface IMowUserService
    {
       Task<ServiceOperationResult<UserDetailDto>> GetUserDetailsById(RequestIdDto entity, CancellationToken ct);
       Task<ServiceOperationResult<long>> CreateUser(UserDetailDto userRequestDataDto, CancellationToken ct);
       Task<ServiceOperationResult<int>> UpdateUser(UserDetailDto userDetailDto, CancellationToken ct);
       Task<ServiceOperationPaginatedResult<IList<UserDetailDto>, PaginationInformationDto>> GetFilteredUser(SearchPaginationRequestDto searchRequestDto, CancellationToken ct);
       Task<ServiceOperationResult<bool>> DeactivateUser(long id, CancellationToken ct);
       Task<ServiceOperationResult<List<RoleDto>>> GetRolesAsync(CancellationToken ct);
       Task<ServiceOperationResult<RoleModulePermissionDto>> GetModulePermissionByRole(RoleModulePermissionRequestDto RoleModulePermission, CancellationToken ct);
    }
}