using Application.Common.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Security
{

    public static class TokenCrypto
    {
        public static string GenerateToken(int byteLength = 32)
        {
            var bytes = RandomNumberGenerator.GetBytes(byteLength);
            return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        public static string GenerateOtp() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

        public static string Sha256(string value) =>
            Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }

    public sealed class OtpHasher
    {
        private readonly byte[] _key;

        public OtpHasher(IOptions<RegistrationSettings> options)
        {
            _key = options.Value.GetSecretBytes();
        }

        public string HashOtp(Guid sessionId, string otp)
        {
            var data = Encoding.UTF8.GetBytes($"{sessionId:N}:{otp}");
            return Convert.ToBase64String(HMACSHA256.HashData(_key, data));
        }
        public static bool FixedTimeEquals(string expectedHash, string actualHash) =>CryptographicOperations.FixedTimeEquals( Encoding.UTF8.GetBytes(expectedHash), Encoding.UTF8.GetBytes(actualHash));
    }
}
