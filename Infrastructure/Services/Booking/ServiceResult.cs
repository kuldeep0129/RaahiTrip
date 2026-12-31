using Application.Common.SystemMessage;
using Application.Dtos.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Booking
{

    internal static class ServiceResult
    {
        public static ApiResponse<object> Ok(object? data, string message = AppMessages.RecordFetchSuccess, int code = 200) =>
            new() { Success = true, StatusCode = code, Message = message, Data = data };

        public static ApiResponse<object> Fail(int code, string message) =>
            new() { Success = false, StatusCode = code, Message = message };
    }
}
