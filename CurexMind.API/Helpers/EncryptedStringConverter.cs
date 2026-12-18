using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CurexMind.API.Helpers
{
    public class EncryptedStringConverter : ValueConverter<string?, string?>
    {
        private static readonly AesEncryptionService DefaultEncryptionService = new();

        public EncryptedStringConverter(IEncryptionService? encryptionService = null, ConverterMappingHints? mappingHints = null)
            : base(
                v => (encryptionService ?? DefaultEncryptionService).Encrypt(v),
                v => (encryptionService ?? DefaultEncryptionService).Decrypt(v),
                mappingHints)
        {
        }
    }
}
