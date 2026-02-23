using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Report;
using MealsOnWheels.Shared.DTO.ReportData.TrayList;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Master
{
    public class ReportController : ApiBaseController<ReportController>
    {
        private readonly IReportService _reportService;
        public ReportController(ILogger<ReportController> logger, IReportService reportService) : base(logger)
        {
            logger.LogInformation("Report Controller Initiated");
            _reportService = reportService;
        }

       
        [HttpGet]
        [Route("/api/report/traylist")]
        public async Task<IActionResult> TrayList([FromQuery] TrayListRequest? customDataDto)
        {
            return Ok(await _reportService.TrayList(customDataDto!, CancellationToken.None));
        }
        [HttpGet]
        [Route("/api/report/driverlist")]
        public async Task<IActionResult> DriverList([FromQuery] CustomListRequest? customDataDto)
        {
            return Ok(await _reportService.DriverList(customDataDto!, CancellationToken.None));
        }

        [HttpGet]
        [Route("/api/report/labellist")]
        public async Task<IActionResult> LabelList([FromQuery] CustomListRequest? customDataDto)
        {
            return Ok(await _reportService.LabelList(customDataDto!, CancellationToken.None));
        }

    }
}
