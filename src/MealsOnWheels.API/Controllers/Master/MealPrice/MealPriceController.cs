using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Master.MealPrice;
using MealsOnWheels.Shared.DTO.PageSetting.MealPrice;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Master.MealPrice
{
    public class MealPriceController : ApiBaseController<MealPriceController>
    {
        private readonly IMealPriceService _mealPriceService;

        public MealPriceController(ILogger<MealPriceController> logger, IMealPriceService dhbService) : base(logger)
        {
            logger.LogInformation("Meal Price Controller Initiated");
            _mealPriceService = dhbService;

        }

        [Route("getmealprice")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _mealPriceService.GetDataAsync(HttpContext.RequestAborted));
        }

        [HttpPost]
        [Route("addmealprice")]
        public async Task<IActionResult> Post(MealPriceRequestDto data)
        {
            return Ok(await _mealPriceService.CreateOrUpdateMealPrice(data, HttpContext.RequestAborted));
        }

        [Route("getmealpricelistwithfilter")]
        [HttpPost]
        public async Task<IActionResult> MealPriceListWithFilter(SearchPaginationRequestDto data)
        {

            return Ok(await _mealPriceService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
        }

        [Route("getmealpricedetailbyid")]
        [HttpPost]
        public async Task<IActionResult> MealPriceDetailById(RequestIdDto data)
        {

            return Ok(await _mealPriceService.MealPriceDetailById(data, HttpContext.RequestAborted));
        }
        [Route("deletemealprice")]
        [HttpPost]
        public async Task<IActionResult> DeleteMealPrice(RequestIdDto data)
        {
            return Ok(await _mealPriceService.DeleteMealPrice(data.Id, HttpContext.RequestAborted));
        }
    }
}
