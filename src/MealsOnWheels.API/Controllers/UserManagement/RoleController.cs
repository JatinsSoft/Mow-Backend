using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.UserManagement;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.UserManagement;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.UserManagement
{
    public class RoleController : ApiBaseController<RoleController>
    {
        private readonly IRoleService _RoleService;

        public RoleController(ILogger<RoleController> logger, IRoleService RoleService) : base(logger)
        {
            logger.LogInformation("Role Controller Initiated");
            _RoleService = RoleService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _RoleService.GetDataAsync(HttpContext.RequestAborted));
        }

        [HttpPost("getpaginatedrolelist")]
        public async Task<IActionResult> GetPaginatedRoleList(SearchPaginationRequestDto PaginationRequestDto)
        {
            return Ok(await _RoleService.GetPaginatedDataAsync(PaginationRequestDto, HttpContext.RequestAborted));
        }

        [HttpPost("getmodulepermissionbyrole")]
        public async Task<IActionResult> GetModulePermissionByRole(RoleModulePermissionRequestDto RoleModulePermission)
        {
            return Ok(await _RoleService.GetModulePermissionByRole(RoleModulePermission, HttpContext.RequestAborted));
        }

        [HttpPost]
        public async Task<IActionResult> Post(RoleModulePermissionDto RoleModulePermission)
        {
            return Ok(await _RoleService.PostDataAsync(RoleModulePermission, HttpContext.RequestAborted));
        }

        [HttpPut]
        public async Task<IActionResult> Put(RoleModulePermissionDto RoleModulePermission)
        {
            return Ok(await _RoleService.PutDataAsync(RoleModulePermission, HttpContext.RequestAborted));
        }

        [HttpPost("rolewiseusers")]
        public async Task<IActionResult> GetDataByRole(List<string> roleNames)
        {
            return Ok(await _RoleService.GetDataByRole(roleNames, HttpContext.RequestAborted));
        }

        [HttpPost("GetActive")]
        public async Task<IActionResult> GetActive(List<string> roleNames,int isActive=0)
        {
            return Ok(await _RoleService.GetActiveDataAsync(roleNames, HttpContext.RequestAborted,isActive));
        }
    }
}