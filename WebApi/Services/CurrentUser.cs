using Application.Common.Exceptions;
using Application.Common.SystemMessage;
using Application.Interface;
using Domain.Common.Constants;

namespace WebApi.Services
{
    public sealed class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _accessor;

        public CurrentUser(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public string UserId =>
            _accessor.HttpContext?.User.FindFirst("sub")?.Value
            ?? throw new UnauthorizedException(AppMessages.Unauthorized);

        public bool IsAdmin =>
            _accessor.HttpContext?.User is { } user &&
            (user.IsInRole(AppRoles.SuperAdmin) || user.IsInRole(AppRoles.Admin));
    }
}
