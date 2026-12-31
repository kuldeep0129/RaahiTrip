using Application.Common.SystemMessage;
using Application.Dtos.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Booking
{
    public abstract class BaseService
    {
        protected ApiResponse<object> Ok(
            object? data,
            string message = AppMessages.RecordFetchSuccess,
            int code = 200)
        {
            return ServiceResult.Ok(data, message, code);
        }

        protected ApiResponse<object> Fail(int code, string message)
        {
            return ServiceResult.Fail(code, message);
        }
    }
}
