using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Model
{
    public sealed record ClientInfo(string? IpAddress, string? UserAgent);
}
