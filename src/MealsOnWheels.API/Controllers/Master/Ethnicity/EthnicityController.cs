using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Master.Ethnicity;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Master.Ethnicity
{
    
    public class EthnicityController : ApiBaseController<EthnicityController>
        {
            private readonly IEthnicityService _ethnicityService;

            public EthnicityController(ILogger<EthnicityController> logger, IEthnicityService ethnicityService) : base(logger)
            {
                logger.LogInformation("Ethnicity Controller Initiated");
                _ethnicityService = ethnicityService;
            }

            [Route("getethnicity")]
            [HttpGet]
            public async Task<IActionResult> Get()
            {
                return Ok(await _ethnicityService.GetDataAsync(HttpContext.RequestAborted));
            }

            [HttpPost]
            [Route("addethnicity")]
            public async Task<IActionResult> Post(EthnicityRequestDataDto data)
            {
                return Ok(await _ethnicityService.CreateOrUpdateEthnicity(data, HttpContext.RequestAborted));
            }

            [Route("getethnicitylistwithfilter")]
            [HttpPost]
            public async Task<IActionResult> MealPriceListWithFilter(SearchPaginationRequestDto data)
            {
                return Ok(await _ethnicityService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
            }

            [Route("getethnicitydetailbyid")]
            [HttpPost]
            public async Task<IActionResult> MealPriceDetailById(RequestIdDto data)
            {
                return Ok(await _ethnicityService.EthnicityDetailById(data, HttpContext.RequestAborted));
            }

            [Route("deleteethnicity")]
            [HttpPost]
            public async Task<IActionResult> DeleteMealPrice(RequestIdDto data)
            {
                return Ok(await _ethnicityService.DeleteEthnicity(data.Id, HttpContext.RequestAborted));
            }
        }
}
