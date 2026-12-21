using System.ComponentModel.DataAnnotations;

namespace Application.Common.Options
{
    public sealed class EncryptionSettings
    {
        public const string SectionName = "Encryption";

        [Required] public string Key { get; set; } = string.Empty;

        public byte[] GetKeyBytes() => SecretKeyParser.ParseBase64Key(Key, "Encryption:Key");
    }
}
