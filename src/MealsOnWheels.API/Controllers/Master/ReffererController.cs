using Microsoft.AspNetCore.Mvc;
using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;

namespace MealsOnWheels.API.Controllers.Master
{
    public class ReferrerController : ApiBaseController<ReferrerController>
    {
        private readonly IReferrerService _referrerService;

        public ReferrerController(ILogger<ReferrerController> logger, IReferrerService referrerService) : base(logger)
        {
            logger.LogInformation("Referrer Controller Initiated");
            _referrerService = referrerService;
        }

        [Route("getreferrer")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _referrerService.GetDataAsync(HttpContext.RequestAborted));
        }

        [Route("addreferrer")]
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdateReferrer(ReferrerDto data)
        {
            return Ok(await _referrerService.CreateOrUpdateReferrer(data, HttpContext.RequestAborted));
        }

        [Route("deletereferrer")]
        [HttpPost]
        public async Task<IActionResult> DeleteReferrer(RequestIdDto data)
        {
            return Ok(await _referrerService.DeleteReferrer(data, HttpContext.RequestAborted));
        }

        [Route("getreferrerdetailsbyid")]
        [HttpPost]
        public async Task<IActionResult> ReferrerDetailById(RequestIdDto data)
        {
            return Ok(await _referrerService.ReferrerDetailById(data, HttpContext.RequestAborted));
        }
        [Route("deactivatereferrer")]
        [HttpPost]
        public async Task<IActionResult> DeactivateReferrer(RequestIdDto data)
        {
            return Ok(await _referrerService.DeactivateReferrer(data.Id, HttpContext.RequestAborted));
        }

        [Route("getallreferrersbystatus")]
        [HttpGet]
        public async Task<IActionResult> GetAllReferrersByStatus(string isActive)
        {
            return Ok(await _referrerService.GetAllReferrersByStatus(isActive, HttpContext.RequestAborted));
        }

        [Route("getreferrerlistwithfilter")]
        [HttpPost]
        public async Task<IActionResult> ReferrerListWithFilter(SearchPaginationRequestDto data)
        {

            return Ok(await _referrerService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
        }

        [Route("getmaxreferralid")]
        [HttpGet]
        public async Task<IActionResult> GetMaxReferralId(CancellationToken ct)
        {
            var result = await _referrerService.GetMaxReferralIdAsync(ct);

            if (!result.Success)
            {
                return BadRequest(result.Error);
            }

            return Ok(result);
        }
    }
}
