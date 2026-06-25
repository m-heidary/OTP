using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace OTP.Core.Services
{
    public static class VaultCryptoService
    {
        private const int KeySize = 32; // 256 bits
        private const int BlockSize = 16; // 128 bits for AES IV

        /// <summary>
        /// تولید بایت‌های تصادفی امن برای Salt یا کلیدها
        /// </summary>
        public static byte[] GenerateRandomBytes(int length)
        {
            byte[] bytes = new byte[length];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(bytes);
            }
            return bytes;
        }

        /// <summary>
        /// مشتق‌سازی کلید از پسورد با استفاده از PBKDF2 (Rfc2898)
        /// </summary>
        public static byte[] DeriveKey(string password, byte[] salt, int iterations, int length = KeySize)
        {
            using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                return deriveBytes.GetBytes(length);
            }
        }

        /// <summary>
        /// رمزنگاری رشته متنی
        /// </summary>
        public static string EncryptString(string plainText, byte[] key)
        {
            if (plainText == null) plainText = string.Empty;
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            return EncryptBytes(plainBytes, key);
        }

        /// <summary>
        /// رمزگشایی به رشته متنی
        /// </summary>
        public static string DecryptString(string encryptedBase64, byte[] key)
        {
            byte[] plainBytes = DecryptBytes(encryptedBase64, key);
            return Encoding.UTF8.GetString(plainBytes);
        }

        /// <summary>
        /// رمزنگاری آرایه‌ای از بایت‌ها با استفاده از AES-256-CBC
        /// </summary>
        public static string EncryptBytes(byte[] plainBytes, byte[] key)
        {
            using (var aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.BlockSize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;

                aes.GenerateIV();
                byte[] iv = aes.IV;

                using (var encryptor = aes.CreateEncryptor(aes.Key, iv))
                {
                    byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                    // ترکیب IV و داده‌های رمز شده در یک آرایه واحد
                    byte[] result = new byte[iv.Length + cipherBytes.Length];
                    Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
                    Buffer.BlockCopy(cipherBytes, 0, result, iv.Length, cipherBytes.Length);

                    return Convert.ToBase64String(result);
                }
            }
        }

        /// <summary>
        /// رمزگشایی داده‌های Base64 به آرایه‌ای از بایت‌ها
        /// </summary>
        public static byte[] DecryptBytes(string encryptedBase64, byte[] key)
        {
            byte[] combinedBytes = Convert.FromBase64String(encryptedBase64);

            using (var aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.BlockSize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;

                byte[] iv = new byte[BlockSize];
                byte[] cipherBytes = new byte[combinedBytes.Length - BlockSize];

                // استخراج IV از ابتدای داده‌ها
                Buffer.BlockCopy(combinedBytes, 0, iv, 0, BlockSize);
                // استخراج داده‌های اصلی رمز شده
                Buffer.BlockCopy(combinedBytes, BlockSize, cipherBytes, 0, cipherBytes.Length);

                aes.IV = iv;

                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                {
                    return decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                }
            }
        }
    }
}
