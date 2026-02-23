using MealsOnWheels.API.ActionFilters;
using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.UserManagement;
using MealsOnWheels.Shared.Config;
using MealsOnWheels.Shared.DTO.Login;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.UserManagement
{
    [AllowApiKeyBypass]
    public class LoginController : ApiBaseController<LoginController>
    {
        private readonly ILoginService _loginService;
        public LoginController(ILogger<LoginController> Logger, ILoginService LoginService, ConfigurationOptions Configuration) : base(Logger)
        {
            Logger.LogInformation("Login Controller Initiated");
            _loginService = LoginService;
        }

        [HttpPost]
        public async Task<IActionResult> Post(UserLoginDto loginModel)
        {
            return Ok(await _loginService.UserLogin(loginModel, false, HttpContext.RequestAborted));
        }
<<<<<<< HEAD
        [HttpPost("GetSSOUserDetails")]
        public async Task<IActionResult> GetSSOUserDetails(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return BadRequest("Email cannot be null or empty.");
            }

            return Ok(await _loginService.GetSSOUserDetails(email, HttpContext.RequestAborted));

        }
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
      
    }
}