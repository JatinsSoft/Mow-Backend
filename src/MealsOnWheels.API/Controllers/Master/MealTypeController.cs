using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Shared.DTO.PageSetting.MealType;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Master
{
    public class MealTypeController : ApiBaseController<MealTypeController>
    {
        private readonly IMealTypeService _mealTypeService;

        public MealTypeController(ILogger<MealTypeController> logger, IMealTypeService dhbService) : base(logger)
        {
            logger.LogInformation("Meal Type Controller Initiated");
            _mealTypeService = dhbService;

        }

        [Route("MealTypeList")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _mealTypeService.GetDataAsync(HttpContext.RequestAborted));
        }

        [HttpPost]
        [Route("CreateOrUpdateMealType")]
        public async Task<IActionResult> Post(MealTypeRequestDto data)
        {
            return Ok(await _mealTypeService.CreateOrUpdateMealType(data, HttpContext.RequestAborted));
        }


        [Route("MealTypeListWithFilter")]
        [HttpPost]
        public async Task<IActionResult> MealTypeListWithFilter(SearchPaginationRequestDto data)
        {

            return Ok(await _mealTypeService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
        }

        [Route("MealTypeDetailById")]
        [HttpPost]
        public async Task<IActionResult> MealTypeDetailById(RequestIdDto data)
        {

            return Ok(await _mealTypeService.MealTypeDetailById(data, HttpContext.RequestAborted));
        }
        [Route("DeleteMealType")]
        [HttpPost]
        public async Task<IActionResult> DeleteMealType(RequestIdDto data)
        {
            return Ok(await _mealTypeService.DeleteMealType(data.Id, HttpContext.RequestAborted));
        }
    }
}

