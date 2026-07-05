using System.Security.Cryptography;
using System.Text;

namespace OTP.Core.Services;

public static class VaultCryptoService
{
    private const int KeySize = 32;
    private const int BlockSize = 16;

    public static byte[] GenerateRandomBytes(int length)
    {
        byte[] bytes = new byte[length];
        RandomNumberGenerator.Fill(bytes);
        return bytes;
    }

    public static byte[] DeriveKey(string password, byte[] salt, int iterations, int length = KeySize)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA1,
            length);
    }

    public static string EncryptString(string plainText, byte[] key)
    {
        plainText ??= string.Empty;
        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        return EncryptBytes(plainBytes, key);
    }

    public static string DecryptString(string encryptedBase64, byte[] key)
    {
        byte[] plainBytes = DecryptBytes(encryptedBase64, key);
        return Encoding.UTF8.GetString(plainBytes);
    }

    public static string EncryptBytes(byte[] plainBytes, byte[] key)
    {
        using var aes = Aes.Create();
        aes.KeySize = 256;
        aes.BlockSize = 128;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.Key = key;
        aes.GenerateIV();

        byte[] iv = aes.IV;
        using var encryptor = aes.CreateEncryptor(aes.Key, iv);
        byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        byte[] result = new byte[iv.Length + cipherBytes.Length];
        Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
        Buffer.BlockCopy(cipherBytes, 0, result, iv.Length, cipherBytes.Length);

        return Convert.ToBase64String(result);
    }

    public static byte[] DecryptBytes(string encryptedBase64, byte[] key)
    {
        byte[] combinedBytes = Convert.FromBase64String(encryptedBase64);

        using var aes = Aes.Create();
        aes.KeySize = 256;
        aes.BlockSize = 128;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.Key = key;

        byte[] iv = new byte[BlockSize];
        byte[] cipherBytes = new byte[combinedBytes.Length - BlockSize];

        Buffer.BlockCopy(combinedBytes, 0, iv, 0, BlockSize);
        Buffer.BlockCopy(combinedBytes, BlockSize, cipherBytes, 0, cipherBytes.Length);

        aes.IV = iv;

        using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        return decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
    }
}
