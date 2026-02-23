using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.UserManagement;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.UserManagement;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.UserManagement
{
    public class MowUserController : ApiBaseController<MowUserController>
    {
        private readonly IMowUserService _userService;

        public MowUserController(ILogger<MowUserController> logger, IMowUserService userService) : base(logger)
        {
            logger.LogInformation("User Controller Initiated");
            _userService = userService;
        }

        [Route("getbyid")]
        [HttpPost]
        public async Task<IActionResult> GetUserById(RequestIdDto data)
        {
            return Ok(await _userService.GetUserDetailsById(data, HttpContext.RequestAborted));
        }
        [HttpPost]
        [Route("createuser")]
        public async Task<IActionResult> Post(UserDetailDto userDto)
        {
            return Ok(await _userService.CreateUser(userDto, HttpContext.RequestAborted));
        }

        [HttpPut]
        [Route("updateuser")]
        public async Task<IActionResult> UpdateUser(UserDetailDto userDetailDto)
        {
            return Ok(await _userService.UpdateUser(userDetailDto, HttpContext.RequestAborted));
        }

        [HttpPost]
        [Route("filteredusers")]
        public async Task<IActionResult> GetPaginatedUsers([FromBody] SearchPaginationRequestDto searchRequestDto)
        {
            return Ok(await _userService.GetFilteredUser(searchRequestDto, HttpContext.RequestAborted));
        }

        [HttpPost]
        [Route("deactivateuser")]
        public async Task<IActionResult> DeactivateUser(RequestIdDto data)
        {
            return Ok(await _userService.DeactivateUser(data.Id, HttpContext.RequestAborted));
        }

        [HttpGet]
        [Route("getroles")]
        public async Task<IActionResult> GetRolesAsync()
        {
            return Ok(await _userService.GetRolesAsync(HttpContext.RequestAborted));
        }

        [HttpPost("getmodulepermissionbyrole")]
        public async Task<IActionResult> GetModulePermissionByRole(RoleModulePermissionRequestDto RoleModulePermission)
        {
            return Ok(await _userService.GetModulePermissionByRole(RoleModulePermission, HttpContext.RequestAborted));
        }
    }
}