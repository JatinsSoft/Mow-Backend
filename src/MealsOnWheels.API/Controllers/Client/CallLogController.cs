using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Client;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Client
{
    public class CallLogController : ApiBaseController<CallLogController>
    {

        private readonly ICallLogsService _callLogService;
        public CallLogController(ILogger<CallLogController> logger, ICallLogsService clientService) : base(logger)
        {
            logger.LogInformation("Call logs Controller Initiated");
            _callLogService = clientService;
        }

        [HttpPost]
        [Route("addcalllog")]
        public async Task<IActionResult> AddCallLog([FromBody] CallLogRequestDto callLog)
        {
            var result = await _callLogService.AddCallLog(callLog, HttpContext.RequestAborted);
            return Ok(result);
        }

        [HttpPost]
        [Route("getcalllogsbyclientid")]
        public async Task<IActionResult> GetCallLogsByClientId(RequestIdDto idDto)
        {
            var result = await _callLogService.GetCallLogsByClientId(idDto, HttpContext.RequestAborted);
            return Ok(result);
        }
        [Route("calllogs")]
        [HttpPost]
        public async Task<IActionResult> MealPriceListWithFilter(SearchPaginationRequestDto data)
        {
            return Ok(await _callLogService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
        }
        [Route("deletecalllogs")]
        [HttpPost]
        public async Task<IActionResult> DeleteCalllog(DeleteCallLogDto data)
        {
            return Ok(await _callLogService.DeleteCallLog(data, HttpContext.RequestAborted));
        }
    }
}
