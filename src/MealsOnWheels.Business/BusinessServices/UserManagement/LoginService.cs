using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.UserManagement;
<<<<<<< HEAD
using MealsOnWheels.Data.Entities.UserManagement;
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Shared.Config;
using MealsOnWheels.Shared.DTO.Login;
using MealsOnWheels.Shared.DTO.UserManagement;
using MealsOnWheels.Shared.OperationResult;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Business.BusinessServices.UserManagement
{
    public class LoginService(ILogger<LoginService> Logger, ConfigurationOptions Configuration, ILoginRepository LoginRepository, IMapper Mapper) : ILoginService
    {
        public async Task<ServiceOperationResult<UserLoginOtpResponseDto>> UserLogin(UserLoginDto userLogin, bool IsInternalUser, CancellationToken ct)
        {
            if (userLogin != null && !string.IsNullOrWhiteSpace(userLogin.EmailId) && (!string.IsNullOrWhiteSpace(userLogin.Password) || IsInternalUser))
            {
                var userLogins = await GetLoginData(userLogin, ct);
                var userData = await GetUserData(userLogin, ct);

                if (userLogins != null && userData != null)
                {
                    Tuple<bool, string> IsValid = ValidateLogin(userLogins, userLogin);
                    if (!IsValid.Item1)
                    {
                        return ServiceOperationResult.CreateWithFailure<UserLoginOtpResponseDto>(IsValid.Item2);
                    }


                    string LoginJwtToken = GenerateJwtToken(userData);

                    UserLoginOtpResponseDto UserLoginOtpResponse = new()
                    {
                        EmailId = userLogin.EmailId.Trim(),
                        // LoginOtp = result?.Payload?.LoginOtp ?? string.Empty,
                        LoginToken = LoginJwtToken ?? string.Empty,
                        UserData = Mapper.Map<UserResponseDataDto>(userData)
                    };

                    return ServiceOperationResult.CreateWithSuccess(UserLoginOtpResponse, ResponseMessagesList.LoginSuccess.GetDescription());
                }
                else
                {
                    Logger.LogWarning("MethodName:{0}|Internal User:{1}|Request Dto:{2}", MethodBase.GetCurrentMethod()?.Name ?? "", IsInternalUser, $"{JsonConvert.SerializeObject(userLogin)} | {ResponseMessagesList.InvalidCrendentials.GetDescription()}");
                    return ServiceOperationResult.CreateWithFailure<UserLoginOtpResponseDto>(ResponseMessagesList.InvalidCrendentials.GetDescription());
                }
            }
            else
            {
                Logger.LogWarning("MethodName:{0}|Internal User:{1}|Request Dto:{2}", MethodBase.GetCurrentMethod()?.Name ?? "", IsInternalUser, $"{JsonConvert.SerializeObject(userLogin)} | {ResponseMessagesList.InvalidCrendentials.GetDescription()}");
                return ServiceOperationResult.CreateWithFailure<UserLoginOtpResponseDto>(ResponseMessagesList.InvalidCrendentials.GetDescription());
            }
        }

<<<<<<< HEAD
        public async Task<ServiceOperationResult<UserLoginOtpResponseDto>> GetSSOUserDetails(string email, CancellationToken ct)
        {
            
            var userData = await LoginRepository.GetUserBySSOEmail(email, ct);
            if (userData != null)
            {
               
                string LoginJwtToken = GenerateJwtToken(userData);

                UserLoginOtpResponseDto UserLoginOtpResponse = new()
                {
                    EmailId = email.Trim(),
                    LoginToken = LoginJwtToken ?? string.Empty,
                    UserData = Mapper.Map<UserResponseDataDto>(userData)
                };

                return ServiceOperationResult.CreateWithSuccess(UserLoginOtpResponse, ResponseMessagesList.LoginSuccess.GetDescription());
            }
            else
            {
                Logger.LogWarning("MethodName:{0}|Message:{1}", MethodBase.GetCurrentMethod()?.Name ?? "",ResponseMessagesList.InvalidCrendentials.GetDescription());
                return ServiceOperationResult.CreateWithFailure<UserLoginOtpResponseDto>(ResponseMessagesList.InvalidCrendentials.GetDescription());
            }
        }
           
        
        private async Task<UserLoginRequestDto> GetLoginData(UserLoginDto userLogin, CancellationToken ct)
        {
            return await LoginRepository.GetUserLogin(userLogin, ct);
        }

        private async Task<UserResponseDataDto> GetUserData(UserLoginDto userLogin, CancellationToken ct)
        {
            var userData = await LoginRepository.GetUserData(userLogin, ct);
            return userData ?? new UserResponseDataDto();
        }

=======
        private async Task<UserLoginRequestDto> GetLoginData(UserLoginDto userLogin, CancellationToken ct)
        {
            return await LoginRepository.GetUserLogin(userLogin, ct);
        }

        private async Task<UserResponseDataDto> GetUserData(UserLoginDto userLogin, CancellationToken ct)
        {
            var userData = await LoginRepository.GetUserData(userLogin, ct);
            return userData ?? new UserResponseDataDto();
        }

>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        private string GenerateJwtToken(UserResponseDataDto UserData)
        {
            try
            {
                ////Generate JWT Token
                var claims = new List<Claim>
                {
                    new(ClaimTypes.Email, UserData.Email),
                    new Claim(ClaimTypes.Name, UserData.FullName),
                    new Claim(ClaimTypes.Role, string.Join(",", UserData.Roles.Select(x => x.Name))),
                    new("UserId", Convert.ToString(UserData.UserId))
                };
                var SecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration.JwtAuthOpt.JwtKey));
                var Credentials = new SigningCredentials(SecurityKey, SecurityAlgorithms.HmacSha256Signature);//HmacSha512
                var Token = new JwtSecurityToken(
                    Configuration.JwtAuthOpt.JwtIssuer,
                    Configuration.JwtAuthOpt.JwtAudience,
                    claims,
                    expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(Configuration.JwtAuthOpt.JwtExpireInMinutes)),
                    signingCredentials: Credentials
                    );
                return new JwtSecurityTokenHandler().WriteToken(Token);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "MethodName:{0}|InnerException:{1}|ErrorMessage:{2}", MethodBase.GetCurrentMethod()?.Name ?? "", ex.InnerException, ex.Message);
                return string.Empty;
            }
        }
        private static Tuple<bool, string> ValidateLogin(UserLoginRequestDto UserLoginData, UserLoginDto userLogin)
        {
            if (!ValidatePassword(UserLoginData.Password, userLogin.Password))
            {
                return new Tuple<bool, string>(false, ResponseMessagesList.InvalidCrendentials.GetDescription());
            }
            return new Tuple<bool, string>(true, string.Empty);
        }
        private static bool ValidatePassword(string storedHashedPassword, string inputPassword)
        {
            ////TODO: Validate Encrypted Password
            return storedHashedPassword == inputPassword;
        }
    }
}