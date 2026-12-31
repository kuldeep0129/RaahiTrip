using Application.Dtos.Common;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controlleres.Booking
{
    [ApiController]
    public abstract class BookingControllerBase : ControllerBase
    {
        // "sub" na ho to exception (403), taaki null kabhi admin scope na ban jaye
        protected string UserId => User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException();

        protected IActionResult Send(ApiResponse<object> res) => StatusCode(res.StatusCode!.Value, res);
    }
}
