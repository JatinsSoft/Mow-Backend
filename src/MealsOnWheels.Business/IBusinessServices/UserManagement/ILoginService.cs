using MealsOnWheels.Data.Entities.UserManagement;
using MealsOnWheels.Shared.DTO.Login;
using MealsOnWheels.Shared.OperationResult;

namespace MealsOnWheels.Business.IBusinessServices.UserManagement
{
    public interface ILoginService
    {
        Task<ServiceOperationResult<UserLoginOtpResponseDto>> UserLogin(UserLoginDto userLogin, bool IsInternalUser, CancellationToken ct);
<<<<<<< HEAD
        Task<ServiceOperationResult<UserLoginOtpResponseDto>> GetSSOUserDetails(string email, CancellationToken ct);

=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
    }
}