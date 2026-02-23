using MealsOnWheels.Data.Extensions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace MealsOnWheels.Business.BusinessServices
{
    public class UserContextService(IHttpContextAccessor httpContextAccessor) : IUserContextService
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public int GetUserId()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue("UserId");
            return int.TryParse(userId, out var id) ? id : 0;
        }
    }
}