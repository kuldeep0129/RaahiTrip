using Application.Dtos.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Price
{
    internal static class PricingReply
    {
        public static ApiResponse<object> Ok(object data, string message, int code = 200) =>
            new() { Success = true, StatusCode = code, Message = message, Data = data };

        public static ApiResponse<object> Fail(int code, string message) =>
            new() { Success = false, StatusCode = code, Message = message };

        public static bool ValidPage(PaginationRequestDto dto) => dto.Page > 0 && dto.PageSize is > 0 and <= 100;
        public static ApiResponse<object> Page<TSource, TDestination>(  PagedResult<TSource> result,Func<TSource, TDestination> mapper,  string message)
        {
            var data = new PagedResult<TDestination>
            {
                Items = result.Items.Select(mapper).ToList(),
                TotalRecords = result.TotalRecords
            };

            return Ok(data, message);
        }
    }
}
