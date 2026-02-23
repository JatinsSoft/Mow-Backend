using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Master.SpecialInstruction;
using MealsOnWheels.Shared.DTO.MasterData.SpecialInstruction;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Master.SpecialInstruction
{


    public class SpecialInstructionController : ApiBaseController<SpecialInstructionController>
    {
        private readonly ISpecialInstructionService _specialInstructionService;

        public SpecialInstructionController(ILogger<SpecialInstructionController> logger, ISpecialInstructionService specialInstructionService) : base(logger)
        {
            logger.LogInformation("Special Instruction Controller Initiated");
            _specialInstructionService = specialInstructionService;
        }

        [Route("getspecialinstruction")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _specialInstructionService.GetDataAsync(HttpContext.RequestAborted));
        }

        [Route("addspecialinstruction")]
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdateSpecialInstruction(SpecialInstructionRequestDto data)
        {
            return Ok(await _specialInstructionService.CreateOrUpdateSpecialInstruction(data, HttpContext.RequestAborted));
        }

        [Route("getspecialinstructiondetailsbyid")]
        [HttpPost]
        public async Task<IActionResult> SpecialInstructionDetailsById(RequestIdDto data)
        {
            return Ok(await _specialInstructionService.SpecialInstructionDetailById(data, HttpContext.RequestAborted));
        }
        [Route("deactivatespecialinstruction")]
        [HttpPost]
        public async Task<IActionResult> DeactivateSpecialInstruction(RequestIdDto data)
        {
            return Ok(await _specialInstructionService.DeactivateSpecialInstruction(data.Id, HttpContext.RequestAborted));
        }

        [Route("getspecialinstructionlistwithfilter")]
        [HttpPost]
        public async Task<IActionResult> SpecialInstructionListWithFilter(SearchPaginationRequestDto data)
        {

            return Ok(await _specialInstructionService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
        }
        [HttpGet("getspecialinstructionsmealtypewise")]
        public async Task<IActionResult> GetSpecialInstructionsMealTypeWise(CancellationToken ct)
        {
            var result = await _specialInstructionService.GetSpecialInstructionsMealTypeWiseAsync(ct);

            if (result.Success)
            {
                return Ok(result.Payload);
            }

            return StatusCode(500, result.Error);
        }
        [Route("getmaxspecialinstructionid")]
        [HttpGet]
        public async Task<IActionResult> GetMaxSpecialInstructionId(CancellationToken ct)
        {
            var result = await _specialInstructionService.GetMaxSpecialInstructionIdAsync(ct);

            if (!result.Success)
            {
                return BadRequest(result.Error);
            }

            return Ok(result);
        }
    }
}
