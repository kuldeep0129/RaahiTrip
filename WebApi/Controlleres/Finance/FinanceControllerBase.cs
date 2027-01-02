using Application.Dtos.Common;
using Application.Dtos.Finance;
using Microsoft.AspNetCore.Mvc;
using WebApi.Controlleres.Booking;

namespace WebApi.Controlleres.Finance
{
    public abstract class FinanceControllerBase : BookingControllerBase
    {
        protected IActionResult Data<T>(T data, string message = "Success", int code = 200) =>
            StatusCode(code, new ApiResponse<T> { Success = true, Message = message, Data = data, StatusCode = code });

        protected IActionResult Paged<T>(PagedResult<T> result, FinanceQuery q) =>
            Ok(new ApiResponse<IReadOnlyList<T>>
            {
                Success = true,
                StatusCode = 200,
                Data = result.Items,
                Pagination = new PaginationDto(q.Page, q.PageSize, result.TotalRecords)
            });
    }
}