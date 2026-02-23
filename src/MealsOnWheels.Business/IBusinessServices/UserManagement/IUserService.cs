using MealsOnWheels.Data.Models.UserManagement;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.UserManagement;
using MealsOnWheels.Shared.OperationResult;

namespace MealsOnWheels.Business.IBusinessServices.UserManagement
{
    public interface IUserService
    {
        Task<ServiceOperationResult<List<UserResponseDataDto>>> GetDataAsync(CancellationToken ct);
        Task<ServiceOperationPaginatedResult<List<UserDataModel>, PaginationInformationDto>> GetPaginatedDataAsync(SearchPaginationRequestDto PaginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<int>> PostDataAsync(UserRequestDataDto userRequestDataDto, CancellationToken ct);
        Task<ServiceOperationResult<int>> PutDataAsync(UserRequestDataDto userRequestDataDto, CancellationToken ct);

    }
}