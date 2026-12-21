using System.Security.Cryptography;
using System.Text;
using Application.Common.Options;
using Application.Interface;
using Microsoft.Extensions.Options;

namespace Infrastructure.Security
{
    // AES-256-GCM. Stored format: Base64(nonce | tag | cipher)
    public sealed class AesFieldEncryptor : IFieldEncryptor
    {
        private const int NonceSize = 12;
        private const int TagSize = 16;
        private readonly byte[] _key;

        public AesFieldEncryptor(IOptions<EncryptionSettings> options)
        {
            _key = options.Value.GetKeyBytes();
            if (_key.Length != 32)
                throw new InvalidOperationException("Encryption:Key must decode to exactly 32 bytes.");
        }

        public string Encrypt(string plainText)
        {
            var plain = Encoding.UTF8.GetBytes(plainText);
            var output = new byte[NonceSize + TagSize + plain.Length];
            var nonce = output.AsSpan(0, NonceSize);
            RandomNumberGenerator.Fill(nonce);

            using var aes = new AesGcm(_key, TagSize);
            aes.Encrypt(nonce, plain, output.AsSpan(NonceSize + TagSize), output.AsSpan(NonceSize, TagSize));
            return Convert.ToBase64String(output);
        }

        public string Decrypt(string cipherText)
        {
            var input = Convert.FromBase64String(cipherText);
            var plain = new byte[input.Length - NonceSize - TagSize];

            using var aes = new AesGcm(_key, TagSize);
            aes.Decrypt(input.AsSpan(0, NonceSize), input.AsSpan(NonceSize + TagSize),
                input.AsSpan(NonceSize, TagSize), plain);
            return Encoding.UTF8.GetString(plain);
        }
    }
}
