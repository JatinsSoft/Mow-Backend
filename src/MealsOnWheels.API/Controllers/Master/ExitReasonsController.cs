using MealsOnWheels.API.Controllers.Abstractions;
using Microsoft.AspNetCore.Mvc;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Shared.DTO.MainData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
namespace MealsOnWheels.API.Controllers.Master
{
    public class ExitReasonsController : ApiBaseController<ExitReasonsController>
    {
        private readonly IExitReasonsService _exitReasonsService;
        public ExitReasonsController(ILogger<ExitReasonsController> logger, IExitReasonsService exitReasonsService) : base(logger)
        {
            _exitReasonsService = exitReasonsService;
            logger.LogInformation("Exit Reasons Controller Initiated");
        }
        [HttpGet]
        [Route("getallexitreasonsdetails")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _exitReasonsService.GetAllExitReasons(HttpContext.RequestAborted));
        }
        [HttpGet]
        [Route("getexitreasonsbyid")]
        public async Task<IActionResult> Get([FromQuery] CustomDataDto? customDataDto)
        {
            return Ok(await _exitReasonsService.GetExitReasonsById(customDataDto, HttpContext.RequestAborted));
        }
        [HttpPost]
        [Route("saveexitreasons")]
        public async Task<IActionResult> Post(ExitReasonsDto exitReasonsDto)
        {
            return Ok(await _exitReasonsService.SaveExitReasons(exitReasonsDto, HttpContext.RequestAborted));
        }
        [HttpPut]
        [Route("updateexitreasons")]
        public async Task<IActionResult> Put(ExitReasonsDto exitReasonsDto)
        {
            return Ok(await _exitReasonsService.UpdateExitReasons(exitReasonsDto, HttpContext.RequestAborted));
        }
        [HttpPost]
        [Route("filteredrecord")]
        public async Task<IActionResult> GetPaginatedExitReasons([FromBody] SearchPaginationRequestDto exitReasonsDto)
        {
            return Ok(await _exitReasonsService.GetFilteredDataAsync(exitReasonsDto, HttpContext.RequestAborted));
        }
        [Route("deactivateexitreason")]
        [HttpPost]
        public async Task<IActionResult> DeactivateExitReason(RequestIdDto data)
        {
            return Ok(await _exitReasonsService.DeactivateExitReason(data.Id, HttpContext.RequestAborted));
        }
    }
}
