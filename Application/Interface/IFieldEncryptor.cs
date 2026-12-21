namespace Application.Interface
{
    public interface IFieldEncryptor
    {
        string Encrypt(string plainText);
        string Decrypt(string cipherText);
    }
}
