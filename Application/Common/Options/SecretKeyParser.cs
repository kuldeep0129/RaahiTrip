using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Options
{
    public static class SecretKeyParser
    {
        public static byte[] ParseBase64Key(string? value, string settingName, int minBytes = 32)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"{settingName} is missing.");

            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(value);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException($"{settingName} must be a valid Base64 string.");
            }

            if (bytes.Length < minBytes)
                throw new InvalidOperationException($"{settingName} must decode to at least {minBytes} bytes.");

            return bytes;
        }
    }
}
