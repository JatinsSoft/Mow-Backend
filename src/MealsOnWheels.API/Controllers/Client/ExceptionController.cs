using MealsOnWheels.API.Controllers.Abstractions;
using MealsOnWheels.Business.IBusinessServices.Client;
using MealsOnWheels.Shared.DTO.Client.Exception;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Client
{
    public class ExceptionController : ApiBaseController<ExceptionController>
    {
        private readonly IExceptionService _exceptionService;
        public ExceptionController(ILogger<ExceptionController> logger, IExceptionService exceptionService) : base(logger)
        {
            logger.LogInformation("Exception Controller Initiated");
            _exceptionService = exceptionService;
        }
        [HttpPost]
        [Route("getexceptionsbyclient")]
        public async Task<IActionResult> GetExceptionsByClientId(RequestIdDto idDto)
        {
            var result = await _exceptionService.GetExceptionsByClientId(idDto, HttpContext.RequestAborted);
            return Ok(result);
        }

        [HttpPost("createorupdateexception")]
        public async Task<IActionResult> CreateOrUpdateException(ExceptionResquestDto entity)
        {
            var result = await _exceptionService.CreateOrUpdateException(entity, HttpContext.RequestAborted);
            return Ok(result);
        }

        [HttpPost]
        [Route("getexceptionsbyid")]
        public async Task<IActionResult> GetExceptionsById(RequestIdDto idDto)
        {
            var result = await _exceptionService.GetExceptionsById(idDto, HttpContext.RequestAborted);
            return Ok(result);
        }
        [Route("deleteexception")]
        [HttpPost]
        public async Task<IActionResult> DeleteException(ExceptionDeleteDto data)
        {
            return Ok(await _exceptionService.DeleteException(data, HttpContext.RequestAborted));
        }

        [HttpPost]
        [Route("searchexceptions")]
        public async Task<IActionResult> GetPaginatedExceptionList(SearchPaginationRequestDto searchPaginationRequestDto)
        {
            return Ok(await _exceptionService.GetFilteredDataAsync(searchPaginationRequestDto, HttpContext.RequestAborted));
        }

        [HttpPost]
        [Route("getkitchenroute")]
        public async Task<IActionResult> GetKitchenRoute(RequestIdDto data)
        {
            return Ok(await _exceptionService.GetKitchenRoute(data, HttpContext.RequestAborted));
        }
    }

}
