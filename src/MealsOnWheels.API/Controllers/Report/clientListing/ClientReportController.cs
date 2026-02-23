using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Report.Client;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Report.clientListing
{
    public class ClientReportController : ApiBaseController<ClientReportController>
    {
        private readonly IClientReportService _clientReportService;
        public ClientReportController(ILogger<ClientReportController> logger, IClientReportService clientReportService) : base(logger)
        {
            logger.LogInformation("Client Report Controller Initiated");
            _clientReportService = clientReportService;
        }

        [HttpPost]
        [Route("clientlisting")]
        public async Task<IActionResult> GetClientListingReport( RequestIdDto request)
        {

            var result = await _clientReportService.GetClientsCsvByKitchenIdAsync(request, HttpContext.RequestAborted);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost]
        [Route("exceptionlisting")]
        public async Task<IActionResult> GetExceptiontListingReport( RequestIdDto request)
        {
            if (request.Id <= 0)
            {
                return BadRequest("Invalid kitchen ID.");
            }
            var result = await _clientReportService.GetExceptionsCsvByKitchenIdAsync(request, HttpContext.RequestAborted);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }



        [HttpPost]
        [Route("driverlistassociation")]
        public async Task<IActionResult> GetDriverAssociation(RequestIdDto request)
        {

            var result = await _clientReportService.GetDriverlistAssociationCsvByKitchenIdAsync(request, HttpContext.RequestAborted);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
    }
}
