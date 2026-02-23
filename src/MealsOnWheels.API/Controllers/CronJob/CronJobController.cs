using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.CronJob;
using MealsOnWheels.Shared.DTO.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.CronJob
{
    public class CronJobController : ApiBaseController<CronJobController>
    {
        private readonly ICronJobServices _cronJobServices;
        public CronJobController(ILogger<CronJobController> logger, ICronJobServices cronJobServices) : base(logger)
        {
            _cronJobServices = cronJobServices;
            logger.LogInformation("Cron Job Controller Initiated");
        }
        [HttpPost]
        [Route("AddOrderDetails")]
        public async Task<IActionResult> Post([FromBody] List<KitchenMatch> kitchenMatch)
        {
            return Ok(await _cronJobServices.AddOrderDetails(kitchenMatch, HttpContext.RequestAborted));
        }
    }
}
