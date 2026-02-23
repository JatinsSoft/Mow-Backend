using MealsOnWheels.Data.Models.UserManagement;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.UserManagement;
using MealsOnWheels.Shared.OperationResult;

namespace MealsOnWheels.Business.IBusinessServices.UserManagement
{
    public interface IRoleService
    {
        Task<ServiceOperationResult<List<RoleDto>>> GetDataAsync(CancellationToken ct);
        Task<ServiceOperationPaginatedResult<List<RoleDataModel>, PaginationInformationDto>> GetPaginatedDataAsync(SearchPaginationRequestDto PaginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<RoleModulePermissionDto>> GetModulePermissionByRole(RoleModulePermissionRequestDto RoleModulePermission, CancellationToken ct);
        Task<ServiceOperationResult<bool>> PostDataAsync(RoleModulePermissionDto RoleModulePermission, CancellationToken ct);
        Task<ServiceOperationResult<bool>> PutDataAsync(RoleModulePermissionDto RoleModulePermission, CancellationToken ct);
        Task<ServiceOperationResult<List<UserResponseDataDto>>> GetDataByRole(List<string> roleNames, CancellationToken ct);
        Task<ServiceOperationResult<List<UserResponseDataDto>>> GetActiveDataAsync(List<string> roleNames, CancellationToken ct, int isactive = 0);
    }
}