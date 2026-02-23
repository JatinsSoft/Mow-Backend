using MealsOnWheels.Data.Entities.UserManagement;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Login;
using MealsOnWheels.Shared.DTO.UserManagement;

namespace MealsOnWheels.Data.IRepository.UserManagement
{
    public interface ILoginRepository : IMowRepository<SystemUser>
    {
        Task<UserLoginRequestDto> GetUserLogin(UserLoginDto userLogin, CancellationToken ct);
        Task<UserResponseDataDto> GetUserByEmail(string email, CancellationToken ct);
        Task<UserResponseDataDto> GetUserData(UserLoginDto userLogin, CancellationToken ct);
        Task<int> UpdateWithAudit(UserLogin entity, CancellationToken ct);
        Task<UserResponseDataDto> GetUserBySSOEmail(string ssoemail, CancellationToken ct);
    }
}