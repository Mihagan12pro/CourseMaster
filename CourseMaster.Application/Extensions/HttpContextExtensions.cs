using CourseMaster.Domain.Enums;
using CourseMaster.Shared.Exceptions.Client;
using Microsoft.AspNetCore.Http;

namespace CourseMaster.Application.Extensions
{
    public static class HttpContextExtensions
    {
        public static Roles GetRole(this IHttpContextAccessor httpContextAccessor)
        {
            var role = httpContextAccessor.HttpContext
                .User
               .FindFirst("role")?
               .Value;

            return (Roles)Enum.Parse(typeof(Roles), role);
        }

        public static Guid GetUserId(this IHttpContextAccessor httpContextAccessor)
        {
            var userId = httpContextAccessor.HttpContext
                .User
               .FindFirst("sub")?
               .Value;

            if (!Guid.TryParse(userId, out var id))
                throw new ForbidException("Invalid user ID!!!");

            return id;
        }
    }
}
