using MealsOnWheels.API.ApiUtils;
using Microsoft.AspNetCore.Mvc;

namespace MealsOnWheels.API.Controllers.Abstractions
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiBaseController<T>(ILogger<T> logger) : ControllerBase
    {
        protected ILogger Logger { get; } = logger;      
        public string BearerToken => ApiHelper.GetAuthorizationToken(HttpContext);
       
    }
}