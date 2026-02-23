using Microsoft.AspNetCore.Mvc;
using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;

namespace MealsOnWheels.API.Controllers.Master
{

    public class RoutesController : ApiBaseController<RoutesController>
    {
        private readonly IRoutesService _routesService;

        public RoutesController(ILogger<RoutesController> logger, IRoutesService dhbService) : base(logger)
        {
            logger.LogInformation("Routes Controller Initiated");
            _routesService = dhbService;

        }

        [Route("RoutesList")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _routesService.GetDataAsync(HttpContext.RequestAborted));
        }

        [Route("CreateOrUpdateRoutes")]
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdateRoute(RoutesDto data)
        {
            return Ok(await _routesService.CreateOrUpdateRoute(data, HttpContext.RequestAborted));
        }


        [Route("RoutesListWithFilter")]
        [HttpPost]
        public async Task<IActionResult> RouteLIstWithFilter(SearchPaginationRequestDto data)
        {

            return Ok(await _routesService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
        }
        [Route("DeleteRoutes")]
        [HttpPost]
        public async Task<IActionResult> DeleteRoute(RequestIdDto data)
        {

            return Ok(await _routesService.DeleteRoute(data, HttpContext.RequestAborted));
        }
        [Route("RoutesDetailsById")]
        [HttpPost]
        public async Task<IActionResult> RouteDetailById(RequestIdDto data)
        {

            return Ok(await _routesService.RouteDetailById(data, HttpContext.RequestAborted));
        }


        [Route("deactivateroute")]
        [HttpPost]
        public async Task<IActionResult> DeactivateRoute(RequestIdDto data)
        {
            return Ok(await _routesService.DeactivateRoute(data.Id, HttpContext.RequestAborted));
        }
    }
}



