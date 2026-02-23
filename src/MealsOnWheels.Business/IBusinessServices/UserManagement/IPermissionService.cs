using MealsOnWheels.Shared.DTO.UserManagement;
using MealsOnWheels.Shared.OperationResult;

namespace MealsOnWheels.Business.IBusinessServices.UserManagement
{
    public interface IPermissionService
    {
        Task<ServiceOperationResult<List<PermissionDto>>> GetDataAsync(CancellationToken ct);
    }
}