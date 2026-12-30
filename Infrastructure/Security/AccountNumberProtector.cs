using Application.Common.Options;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Security
{
    public class AccountNumberProtector
    {
        private const int NonceSize = 12;
        private const int TagSize = 16;
        private readonly byte[] _key;

        public AccountNumberProtector(IConfiguration configuration)
        {
            _key = SecretKeyParser.ParseBase64Key(configuration["Encryption:AccountNumberKey"], "Encryption:AccountNumberKey");
            if (_key.Length != 32)
                throw new InvalidOperationException("Encryption:AccountNumberKey must be exactly 32 bytes.");
        }

        public string Encrypt(string value)
        {
            var plain = Encoding.UTF8.GetBytes(value);
            var output = new byte[NonceSize + TagSize + plain.Length];
            var nonce = output.AsSpan(0, NonceSize);
            RandomNumberGenerator.Fill(nonce);

            using var aes = new AesGcm(_key, TagSize);
            aes.Encrypt(nonce, plain, output.AsSpan(NonceSize + TagSize), output.AsSpan(NonceSize, TagSize));
            return Convert.ToBase64String(output);
        }

        public string Decrypt(string value)
        {
            var input = Convert.FromBase64String(value);
            var plain = new byte[input.Length - NonceSize - TagSize];

            using var aes = new AesGcm(_key, TagSize);
            aes.Decrypt(input.AsSpan(0, NonceSize), input.AsSpan(NonceSize + TagSize), input.AsSpan(NonceSize, TagSize), plain);
            return Encoding.UTF8.GetString(plain);
        }
    }
}
