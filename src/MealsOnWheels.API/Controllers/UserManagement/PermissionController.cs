using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.UserManagement;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.UserManagement
{
    public class PermissionController : ApiBaseController<PermissionController>
    {
        private readonly IPermissionService _permissionService;

        public PermissionController(ILogger<PermissionController> logger, IPermissionService permissionService) : base(logger)
        {
            logger.LogInformation("Permission Controller Initiated");
            _permissionService = permissionService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _permissionService.GetDataAsync(HttpContext.RequestAborted));
        }
    }
}