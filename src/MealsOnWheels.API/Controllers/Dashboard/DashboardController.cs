using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Dashboard;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;
namespace MealsOnWheels.API.Controllers.Dashboard
{
    public class DashboardController : ApiBaseController<DashboardController>
    {
        private readonly IDashboardService _dashboardService;
        public DashboardController(ILogger<DashboardController> logger, IDashboardService dashboardService) : base(logger)
        {
            _dashboardService = dashboardService;
            logger.LogInformation("Dashboard Controller Initiated");
        }
        [HttpGet]
        [Route("getclientsummary")]
        public async Task<IActionResult> GetClientSummary()
        {
            return Ok(await _dashboardService.GetClientSummary(HttpContext.RequestAborted));
        }
        [HttpGet]
        [Route("getrecentclients")]
        public async Task<IActionResult> GetRecentClients()
        {
            return Ok(await _dashboardService.GetRecentClients(HttpContext.RequestAborted));
        }
        [HttpPost]
        [Route("getmealsummary")]
        public async Task<IActionResult> GetMealSummary(RequestIdDto data)
        {
            return Ok(await _dashboardService.GetMealSummary(data.Id, HttpContext.RequestAborted));
        }
    }
}