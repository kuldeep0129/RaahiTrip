using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common.ConstrantEnums
{
    public enum ApiStausCode
    {
        [Description("Created")]
        Created = 201,
        [Description("Ok")]
        Ok = 200,
        [Description("Forbidden")]
        Forbidden = 403,
        [Description("BadRequest")]
        BadRequest = 400,
        [Description("UnAuthorized")]
        UnAuthorized = 401,
        [Description("NotFound")]
        NotFound = 404,
        [Description("Internal Server Error")]
        InternalServerError = 500,
        [Description("Not Method Impelmented")]
        NotMethodImpelmented = 501
    }
}
