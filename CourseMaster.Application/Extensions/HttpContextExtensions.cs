using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CourseMaster.Application.Extensions
{
    public static class HttpContextExtensions
    {
        public static Guid GetUserId(this IHttpContextAccessor httpContext)
        {
            var userId = httpContext.HttpContext
                .User
               .FindFirst("sub")?
               .Value;

            if (!Guid.TryParse(userId, out var id))
                throw new UnauthorizedAccessException("Invalid user ID!!!");

            return id;
        }
    }
}
