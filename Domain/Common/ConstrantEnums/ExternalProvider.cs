using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common.ConstrantEnums
{
    public enum ExternalProvider
    {
        Google = 1,
        Facebook = 2
    }

    public enum RegistrationProvider
    {
        Email = 1,
        Google = 2,
        Facebook = 3
    }

    public enum Gender
    {
        NotSpecified = 0,
        Male = 1,
        Female = 2,
        Other = 3
    }
}
