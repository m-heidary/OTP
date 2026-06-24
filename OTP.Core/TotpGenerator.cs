using System;
using System.IO;
using System.Security.Cryptography;

namespace OTP.Core
{
    public static class TotpGenerator
    {
        public static string GenerateTotp(
            string base32Secret,
            int digits = 6,
            int period = 30,
            string algorithm = "SHA1")
        {
            return GenerateTotpAtTime(
                base32Secret,
                DateTimeOffset.UtcNow,
                digits,
                period,
                algorithm);
        }

        public static string GenerateTotpAtTime(
            string base32Secret,
            DateTimeOffset timestamp,
            int digits = 6,
            int period = 30,
            string algorithm = "SHA1")
        {
            if (string.IsNullOrWhiteSpace(base32Secret))
                throw new ArgumentException("Secret cannot be empty.", "base32Secret");

            if (digits <= 0 || digits > 10)
                throw new ArgumentOutOfRangeException("digits", "Digits must be between 1 and 10.");

            if (period <= 0)
                throw new ArgumentOutOfRangeException("period", "Period must be greater than zero.");

            byte[] secretBytes = Base32Decode(base32Secret);

            long unixTime = timestamp.ToUnixTimeSeconds();
            long counter = unixTime / period;

            return GenerateHotp(secretBytes, counter, digits, algorithm);
        }

        public static int GetRemainingSeconds(int period = 30)
        {
            if (period <= 0)
                throw new ArgumentOutOfRangeException("period", "Period must be greater than zero.");

            long unixTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            int elapsed = (int)(unixTime % period);

            return period - elapsed;
        }

        private static string GenerateHotp(
            byte[] secretBytes,
            long counter,
            int digits,
            string algorithm)
        {
            byte[] counterBytes = BitConverter.GetBytes(counter);

            if (BitConverter.IsLittleEndian)
                Array.Reverse(counterBytes);

            byte[] hash;

            using (HMAC hmac = CreateHmac(secretBytes, algorithm))
            {
                hash = hmac.ComputeHash(counterBytes);
            }

            int offset = hash[hash.Length - 1] & 0x0F;

            int binaryCode =
                ((hash[offset] & 0x7F) << 24) |
                ((hash[offset + 1] & 0xFF) << 16) |
                ((hash[offset + 2] & 0xFF) << 8) |
                (hash[offset + 3] & 0xFF);

            int divisor = 1;

            for (int i = 0; i < digits; i++)
                divisor *= 10;

            int otp = binaryCode % divisor;

            return otp.ToString().PadLeft(digits, '0');
        }

        private static HMAC CreateHmac(byte[] key, string algorithm)
        {
            string normalized = (algorithm ?? "SHA1").Trim().ToUpperInvariant();

            if (normalized == "SHA1")
                return new HMACSHA1(key);

            if (normalized == "SHA256")
                return new HMACSHA256(key);

            if (normalized == "SHA512")
                return new HMACSHA512(key);

            throw new ArgumentException("Unsupported algorithm: " + algorithm, "algorithm");
        }

        private static byte[] Base32Decode(string input)
        {
            const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

            string normalized = input
                .Trim()
                .Replace(" ", string.Empty)
                .Replace("-", string.Empty)
                .Replace("=", string.Empty)
                .ToUpperInvariant();

            int bitBuffer = 0;
            int bitCount = 0;

            using (MemoryStream output = new MemoryStream())
            {
                foreach (char c in normalized)
                {
                    int value = alphabet.IndexOf(c);

                    if (value < 0)
                        throw new FormatException("Invalid Base32 character: " + c);

                    bitBuffer = (bitBuffer << 5) | value;
                    bitCount += 5;

                    if (bitCount >= 8)
                    {
                        bitCount -= 8;
                        byte b = (byte)((bitBuffer >> bitCount) & 0xFF);
                        output.WriteByte(b);
                    }
                }

                return output.ToArray();
            }
        }
    }
}
