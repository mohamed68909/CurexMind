namespace CurexMind.API.Helpers
{
    public interface IEncryptionService
    {
        string? Encrypt(string? plainText);
        string? Decrypt(string? cipherText);
    }
}
