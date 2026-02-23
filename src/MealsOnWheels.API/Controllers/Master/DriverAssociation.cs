using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Master
{
  
    public class DriverAssociation : ApiBaseController<DriverAssociation>
    {
        private readonly IDriverAssociationService _driverService;

        public DriverAssociation(ILogger<DriverAssociation> logger, IDriverAssociationService dhbService) : base(logger)
        {
            logger.LogInformation("Routes Controller Initiated");
            _driverService = dhbService;

        }

        [Route("DriverAssociationList")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _driverService.GetDataAsync(HttpContext.RequestAborted));
        }

        [Route("CreateOrUpdateDriverAssociation")]
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdateDriverAssociation(DriverAssociationDto data)
        {
            return Ok(await _driverService.CreateOrUpdateDriverAssociation(data, HttpContext.RequestAborted));
        }


        [Route("DriverAssociationListWithFilter")]
        [HttpPost]
        public async Task<IActionResult> DriverAssociationListWithFilter(SearchPaginationRequestDto data)
        {

            return Ok(await _driverService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
        }
        
        [Route("DriverAssociationDetailsById")]
        [HttpPost]
        public async Task<IActionResult> DriverAssociationDetailById(RequestIdDto data)
        {

            return Ok(await _driverService.DriverAssociationDetailById(data, HttpContext.RequestAborted));
        }

        [Route("deactivatedriverassociation")]
        [HttpPost]
        public async Task<IActionResult> DeactivateDriverAssociation(RequestIdDto data)
        {
            return Ok(await _driverService.DeactivateDriverAssociation(data.Id, HttpContext.RequestAborted));
        }
    }
}
