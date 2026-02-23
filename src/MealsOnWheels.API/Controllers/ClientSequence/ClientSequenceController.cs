using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.ClientSequence;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.ClientSequence
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientSequenceController : ApiBaseController<ClientSequenceController>
    {
        private readonly IClientSequenceService _clientSequenceService;

        public ClientSequenceController(ILogger<ClientSequenceController> logger, IClientSequenceService clientService) : base(logger)
        {
            logger.LogInformation("Edit Client Sequence Controller Initiated");
            _clientSequenceService = clientService;
        }

        [HttpGet("ClientSequence")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _clientSequenceService.GetDataAsync(HttpContext.RequestAborted));
        }

        [HttpPost("UpdateClientSequence")]
        public async Task<IActionResult> Update(ClientSequenceRequestDto data)
        {
            return Ok(await _clientSequenceService.UpdateClientSequence(data, HttpContext.RequestAborted));
        }

        [HttpPost("searchClientsequence")]
        public async Task<IActionResult> ClientSequenceListWithFilter(SearchPaginationRequestDto data)
        {
            return Ok(await _clientSequenceService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
        }

        [HttpPost("ClientSequenceDetailsById")]
        public async Task<IActionResult> ClientSequenceDetailById(RequestIdDto data)
        {
            return Ok(await _clientSequenceService.ClientSequenceDetailById(data, HttpContext.RequestAborted));
        }

        [HttpPost("RouteDetailsById")]
        public async Task<IActionResult> GetRoutesByKitchenId([FromBody] RequestIdDto data)
        {
            if (data?.Id <= 0)
                return BadRequest("Invalid kitchen ID.");

            var result = await _clientSequenceService.GetRoutesByKitchenId(data.Id, HttpContext.RequestAborted);
            return Ok(result);
        }



        [HttpPost("ClientsByKitchenAndRoute")]
        public async Task<IActionResult> GetClientsByRouteId([FromBody] RequestIdDto data)
        {
            if (data?.Id <= 0)
                return BadRequest("Invalid route ID.");

            var result = await _clientSequenceService.GetClientsByRouteId(data.Id, HttpContext.RequestAborted);

            return result.Success ? Ok(result.Payload) : BadRequest(result.Error);
        }


    }
}


