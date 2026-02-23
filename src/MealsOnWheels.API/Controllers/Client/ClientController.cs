using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Client;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Client
{
    public class ClientController : ApiBaseController<ClientController>
    {
        private readonly IClientService _clientService;

        public ClientController(ILogger<ClientController> logger, IClientService clientService) : base(logger)
        {
            logger.LogInformation("Client Controller Initiated");
            _clientService = clientService;
        }

        /// <summary>
        /// Gets the list of Clients.
        /// </summary>
        /// <returns>A list of Client data.</returns>
        [Route("clients")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _clientService.GetDataAsync(HttpContext.RequestAborted));

        }
        [Route("searchclients")]
        [HttpPost]
        public async Task<IActionResult> ClientListWithFilter(SearchPaginationRequestDto data)
        {

            return Ok(await _clientService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
        }



        [HttpPost]
        [Route("CreateOrUpdateClient")]
        public async Task<IActionResult> Post(ClientDetailRequestDto data)
        {
            return Ok(await _clientService.CreateOrUpdateClient(data, HttpContext.RequestAborted));
        }

      

        [HttpPost]
        [Route("mealdetails")]
        public async Task<IActionResult> AddMealDetailsInfo(ClientMealDetailsDto clientInfo)
        {
            var result = await _clientService.AddClientMealInfo(clientInfo, HttpContext.RequestAborted);
            return Ok(result);
        }

        [HttpPost]
        [Route("getmealdetailsbyclientid")]
        public async Task<IActionResult> GetMealDetailsByClientId(RequestIdDto idDto)
        {
            var result = await _clientService.GetMealDetailsByClientId(idDto, HttpContext.RequestAborted);
            return Ok(result);
        }
        [HttpPost]
        [Route("getmealhistory")]
        public async Task<IActionResult> GetRecordsByClientId([FromBody] SearchPaginationRequestDto request)
        {
            var result = await _clientService.GetMealHistoryRecordsByClientId(request, HttpContext.RequestAborted);
            return Ok(result);
        }

        [HttpPost]
        [Route("addfeedback")]
        public async Task<IActionResult> AddFeedback(MealHistorySmartqFeedbackDto feedback)
        {
            var result = await _clientService.AddFeedback(feedback, HttpContext.RequestAborted);
            return Ok(result);
        }
        [HttpPost]
        [Route("deletefeedback")]
        public async Task<IActionResult> DeleteFeedback(RequestOrderIdDto feedbackId, CancellationToken ct)
        {
            var result = await _clientService.DeleteFeedback(feedbackId, ct);
            return Ok(result);

        }

        [Route("ClientDetailsById")]
        [HttpPost]
        public async Task<IActionResult> ClientBaseDetailDetailById(RequestIdDto data)
        {

            return Ok(await _clientService.ClientBaseDetailById(data, HttpContext.RequestAborted));
        }

        [HttpPost("searchClientsequence")]
        public async Task<IActionResult> ClientSequenceListWithFilter(SearchPaginationRequestDto data)
        {
            return Ok(await _clientService.GetFilteredDataAsync(data, HttpContext.RequestAborted));
        }
        [HttpPost]
        [Route("getmealinfo")]
        public async Task<IActionResult> GetMealInfo([FromBody] MealInfoRequestDto request)
        {
            var result = await _clientService.GetMealInfo(request, HttpContext.RequestAborted);
            return Ok(result);
        }

        [HttpPost]
        [Route("getmealinfopdf")]
        public async Task<IActionResult> GetMealInfoPDF([FromBody] MealInfoRequestDto request)
        {
            var result = await _clientService.LabelList(request, HttpContext.RequestAborted);

            return Ok(result);
        }

        [HttpPost("kitchenDetailsById")]
        public async Task<IActionResult> GetKitchenByDhbId([FromBody] RequestIdDto data)
        {
            if (data?.Id <= 0)
                return BadRequest("Invalid Dhb ID.");

            var result = await _clientService.GetKitchenByDhbId(data.Id, HttpContext.RequestAborted);
            return Ok(result);
        }
        [HttpPost("RouteDetailsById")]
        public async Task<IActionResult> GetRoutesByKitchenId([FromBody] RequestIdDto data)
        {
            if (data?.Id <= 0)
                return BadRequest("Invalid kitchen ID.");

            var result = await _clientService.GetRoutesByKitchenId(data.Id, HttpContext.RequestAborted);
            return Ok(result);
        }

        [HttpPost("ClientsByKitchenAndRoute")]
        public async Task<IActionResult> GetClientsByRouteId([FromBody] RequestIdDto data)
        {
            if (data?.Id <= 0)
                return BadRequest("Invalid route ID.");

            var result = await _clientService.GetClientsByRouteId(data.Id, HttpContext.RequestAborted);

            return result.Success ? Ok(result.Payload) : BadRequest(result.Error);
        }

        [Route("getemergencyrelationship")]
        [HttpGet]
        public async Task<IActionResult> GetEmergencyRelationship()
        {
            var result = await _clientService.GetEmergencyRelationship(HttpContext.RequestAborted);
            return result.Success ? Ok(result) : BadRequest(result);
        }
<<<<<<< HEAD
        [HttpPost]
        [Route("creditmeal")]
        public async Task<IActionResult> AddCreditMeal(MealHistoryCreditMealDto request)
        {
            var result = await _clientService.AddCreditMeal(request, HttpContext.RequestAborted);
            return Ok(result);
        }
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
    }
}

