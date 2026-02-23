using MealsOnWheels.API.Controllers.Abstractions;
using Microsoft.AspNetCore.Mvc;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
namespace MealsOnWheels.API.Controllers.Master
{
    public class KitchenController : ApiBaseController<KitchenController>
    {
        private readonly IKitchenDetailsService _kitchenDetailsService;
        public KitchenController(ILogger<KitchenController> logger, IKitchenDetailsService kitchenDetailsService) : base(logger)
        {
            _kitchenDetailsService = kitchenDetailsService;
            logger.LogInformation("Kitchen Controller Initiated");
        }
        [HttpGet]
        [Route("getallkitchendetails")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _kitchenDetailsService.GetAllKitchenDetails(HttpContext.RequestAborted));
        }
        [HttpGet]
        [Route("getallkitchendetailsforReport")]
        public async Task<IActionResult> GetForReport()
        {
            return Ok(await _kitchenDetailsService.GetAllKitchenDetailsforReport(HttpContext.RequestAborted));
        }
        [HttpGet]
        [Route("getallkitchendetailClient")]
        public async Task<IActionResult> GetForClient()
        {
            return Ok(await _kitchenDetailsService.GetAllKitchenDetailClient(HttpContext.RequestAborted));
        }
        [HttpGet]
        [Route("getkitchens")]
        public async Task<IActionResult> GetKitchens()
        {
            return Ok(await _kitchenDetailsService.GetKitchens(HttpContext.RequestAborted));
        }
        [HttpPost]
        [Route("getkitchendetailsbyid")]
        public async Task<IActionResult> GetKitchenDetailsById(RequestIdDto data)
        {
            return Ok(await _kitchenDetailsService.GetKitchenDetailsById(data.Id, HttpContext.RequestAborted));
        }
        [HttpPost]
        [Route("savekitchendetails")]
        public async Task<IActionResult> Post(KitchenDataDto kitchenDataDto)
        {

            return Ok(await _kitchenDetailsService.SaveKitchenDetails(kitchenDataDto, HttpContext.RequestAborted));
        }
        [HttpPut]
        [Route("updatekitchendetails")]
        public async Task<IActionResult> Put(KitchenDataDto kitchenDataDto)
        {
            return Ok(await _kitchenDetailsService.UpdateKitchenDetails(kitchenDataDto, HttpContext.RequestAborted));
        }
        [HttpPost]
        [Route("filteredrecord")]
        public async Task<IActionResult> GetPaginatedKitchenList([FromBody] SearchPaginationRequestDto kitchenDataDto)
        {
            return Ok(await _kitchenDetailsService.GetFilteredDataAsync(kitchenDataDto, HttpContext.RequestAborted));
        }
        [Route("deactivatekitchen")]
        [HttpPost]
        public async Task<IActionResult> DeactivateKitchen(RequestIdDto data)
        {
            return Ok(await _kitchenDetailsService.DeactivateKitchen(data.Id, HttpContext.RequestAborted));
        }
    }
}
