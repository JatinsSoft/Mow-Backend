using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Referral;
using MealsOnWheels.Shared.DTO.Referral;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Referral
{
    public class ReferralController : ApiBaseController<ReferralController>
    {
        private readonly IReferralService _referralService;

        public ReferralController(ILogger<ReferralController> logger, IReferralService referralService) : base(logger)
        {
            logger.LogInformation("Referral Controller Initiated");
            _referralService = referralService;
        }

        [HttpPost]
        [Route("referral")]
        public async Task<IActionResult> Post(ReferralFormDto data)
        {
            return Ok(await _referralService.CreateOrUpdateReferral(data, HttpContext.RequestAborted));
        }

        [HttpPost]
        [Route("getpdf")]
        public Task<IActionResult> GeneratePdf(ReferralFormDto formData)
        {
            return Task.FromResult<IActionResult>(Ok(_referralService.GeneratePdf(formData, HttpContext.RequestAborted)));
        }
    }
}
