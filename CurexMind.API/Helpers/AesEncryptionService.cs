using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace CurexMind.API.Helpers
{
    public class AesEncryptionService : IEncryptionService
    {
        private const string Prefix = "ENC:";
        private readonly byte[] _key;

        // Default 256-bit key for local/testing fallback if configuration key is not supplied
        private static readonly byte[] DefaultKey = SHA256.HashData(Encoding.UTF8.GetBytes("CurexMind_HealthTech_HIPAA_Secure_Key_2026!#"));

        public AesEncryptionService(IConfiguration? configuration = null)
        {
            var configuredKey = configuration?["Encryption:Key"];
            if (!string.IsNullOrWhiteSpace(configuredKey))
            {
                _key = SHA256.HashData(Encoding.UTF8.GetBytes(configuredKey));
            }
            else
            {
                _key = DefaultKey;
            }
        }

        public string? Encrypt(string? plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return plainText;

            // If already encrypted, return as is
            if (plainText.StartsWith(Prefix, StringComparison.Ordinal))
                return plainText;

            using var aes = Aes.Create();
            aes.Key = _key;
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            
            // Prepend IV
            ms.Write(aes.IV, 0, aes.IV.Length);

            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs, Encoding.UTF8))
            {
                sw.Write(plainText);
            }

            var cipherBytes = ms.ToArray();
            return Prefix + Convert.ToBase64String(cipherBytes);
        }

        public string? Decrypt(string? cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return cipherText;

            // If not prefixed with ENC:, it's legacy plain text; return as is
            if (!cipherText.StartsWith(Prefix, StringComparison.Ordinal))
                return cipherText;

            try
            {
                var rawBase64 = cipherText[Prefix.Length..];
                var fullCipherBytes = Convert.FromBase64String(rawBase64);

                using var aes = Aes.Create();
                aes.Key = _key;

                var iv = new byte[aes.BlockSize / 8]; // 16 bytes for AES
                if (fullCipherBytes.Length < iv.Length)
                    return cipherText;

                Buffer.BlockCopy(fullCipherBytes, 0, iv, 0, iv.Length);
                aes.IV = iv;

                using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using var ms = new MemoryStream(fullCipherBytes, iv.Length, fullCipherBytes.Length - iv.Length);
                using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                using var sr = new StreamReader(cs, Encoding.UTF8);

                return sr.ReadToEnd();
            }
            catch
            {
                // In case of any decryption failure (e.g. tampering), return original string safely
                return cipherText;
            }
        }
    }
}
