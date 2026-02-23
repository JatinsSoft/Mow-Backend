using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;
namespace MealsOnWheels.API.Controllers.Master;

public class CityController : ApiBaseController<CityController>
{
    private readonly ICityService _cityService;

    public CityController(ILogger<CityController> logger, ICityService dhbService) : base(logger)
    {
        logger.LogInformation("City Controller Initiated");
        _cityService = dhbService;

    }

    [Route("CityList")]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _cityService.GetDataAsync(HttpContext.RequestAborted));
    }

    [HttpPost]
    [Route("CreateOrUpdateCity")]
    public async Task<IActionResult> Post(CityRequestDto data)
    {
        return Ok(await _cityService.CreateOrUpdateCity(data, HttpContext.RequestAborted));
    }


    [Route("CityListWithFilter")]
    [HttpPost]
    public async Task<IActionResult> CityListWithFilter(SearchPaginationRequestDto data)
    {

        return Ok(await _cityService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
    }

    [Route("CityDetailById")]
    [HttpPost]
    public async Task<IActionResult> CityDetailById(RequestIdDto data)
    {

        return Ok(await _cityService.CityDetailById(data, HttpContext.RequestAborted));
    }
    [Route("DeleteCity")]
    [HttpPost]
    public async Task<IActionResult> DeleteCity(RequestIdDto data)
    {
        return Ok(await _cityService.DeleteCity(data.Id, HttpContext.RequestAborted));
    }
}

