using Microsoft.AspNetCore.Mvc;
using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;

namespace MealsOnWheels.API.Controllers.Master
{
    public class DhbController : ApiBaseController<DhbController>
    {
        private readonly IDhbService _dhbService;

        public DhbController(ILogger<DhbController> logger, IDhbService dhbService) : base(logger)
        {
            logger.LogInformation("Dhb Controller Initiated");
            _dhbService = dhbService;

        }

        [Route("getdhb")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _dhbService.GetDataAsync(HttpContext.RequestAborted));
        }

        [HttpPost]
        [Route("adddhb")]
        public async Task<IActionResult> Post(DhbRequestDto data)
        {
            return Ok(await _dhbService.CreateOrUpdateDhb(data, HttpContext.RequestAborted));
        }
        
        
        [Route("getdhblistwithfilter")]
        [HttpPost]
        public async Task<IActionResult> DhbListWithFilter(SearchPaginationRequestDto data)
        {

            return Ok(await _dhbService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
        }
        [Route("deletedhb")]
        [HttpPost]
        public async Task<IActionResult> DeleteDhb(RequestIdDto data)
        {
            
            return Ok(await _dhbService.DeleteDhb(data, HttpContext.RequestAborted));
        }
        [Route("getdhbdetailsbyid")]
        [HttpPost]
        public async Task<IActionResult> DhbDetailById(RequestIdDto data)
        {
            
            return Ok(await _dhbService.DhbDetailById(data, HttpContext.RequestAborted));
        }
        [Route("deactivatedhb")]
        [HttpPost]
        public async Task<IActionResult> DeactivateDhb(RequestIdDto data)
        {
            return Ok(await _dhbService.DeactivateDhb(data.Id, HttpContext.RequestAborted));
        }

        [Route("getmaxdhbid")]
        [HttpGet]
        public async Task<IActionResult> GetMaxDhbId(CancellationToken ct)
        {
            try
            {
                var maxDhbId = await _dhbService.GetMaxDhbIdAsync(ct);
                return Ok(maxDhbId);
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                Console.WriteLine($"An error occurred: {ex.Message}");
                return StatusCode(500, "An error occurred while retrieving the maximum DhbId.");
            }
        }
    }
}
