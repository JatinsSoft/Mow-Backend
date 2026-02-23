using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.UserManagement;
using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.UserManagement;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Business.BusinessServices.UserManagement
{
    public class MowUserService(IMowUserRepository userRepository, IMapper mapper) : IMowUserService
    {
      
        public async Task<ServiceOperationResult<UserDetailDto>> GetUserDetailsById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0)
            {
                var userData = await userRepository.GetUserDataById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(userData, string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<UserDetailDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }
        public async Task<ServiceOperationResult<long>> CreateUser(UserDetailDto userRequestDataDto, CancellationToken ct)
        {
           var user =  await userRepository.CreateNewUser(userRequestDataDto, ct);
            if(user > 0)
            {
                return ServiceOperationResult.CreateWithSuccess(user, ResponseMessagesList.UserSuccess.GetDescription());
            }
            else
            {
                return ServiceOperationResult.CreateWithFailure<long>(ResponseMessagesList.UserEmailExist.GetDescription());
            }
            
        }

        public async Task<ServiceOperationResult<int>> UpdateUser(UserDetailDto userDetailDto, CancellationToken ct)
        {
            var result = await userRepository.UpdateUserData(userDetailDto, ct);
            if (result > 0)
            {
                return ServiceOperationResult.CreateWithSuccess(result, "User updated successfully.");
            }
            return ServiceOperationResult.CreateWithFailure<int>("Failed to update user.");
        }

        public async Task<ServiceOperationPaginatedResult<IList<UserDetailDto>, PaginationInformationDto>> GetFilteredUser(SearchPaginationRequestDto searchRequestDto, CancellationToken ct)
        {
            bool Isactive = searchRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(searchRequestDto?.PaginationRequestDto ?? new PaginationRequestDto());
            var (users, pageInfo) = await userRepository.GetFilteredUsers(paginationParams, Isactive, searchRequestDto?.Search?? string.Empty, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(users, mapper.Map<PaginationInformationDto>(pageInfo));
        }

        public async Task<ServiceOperationResult<bool>> DeactivateUser(long id, CancellationToken ct)
        {
            var result = await userRepository.DeactivateUserData(id, ct);
            if (result)
            {
                return ServiceOperationResult.CreateWithSuccess(true, "User deactivated successfully.");
            }
            return ServiceOperationResult.CreateWithFailure<bool>("Failed to deactivate user.");
        }

        public async Task<ServiceOperationResult<List<RoleDto>>> GetRolesAsync(CancellationToken ct)
        {
            var roles = await userRepository.GetRolesAsync(ct);
            if (roles != null && roles.Any())
            {
                return ServiceOperationResult.CreateWithSuccess(roles, "Roles retrieved successfully.");
            }
            return ServiceOperationResult.CreateWithFailure<List<RoleDto>>("No roles found.");
        }

        public async Task<ServiceOperationResult<RoleModulePermissionDto>> GetModulePermissionByRole(RoleModulePermissionRequestDto RoleModulePermission, CancellationToken ct)
        {
            var result = await userRepository.GetModulePermissionByRole(RoleModulePermission, ct);

            return ServiceOperationResult.CreateWithSuccess(result, ResponseMessagesList.DataSuccessfullyRetrieved.GetDescription());
        }

    }
}