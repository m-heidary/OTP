using System;
using System.Security.Cryptography;
using System.Text;

namespace OTP.Core.Services
{
    public static class TotpGenerator
    {
        // حالت ۱: برای سازگاری با کد قدیمی Validator (۴ آرگومان)
        public static string GenerateTotp(string secret, int digits, int period, string algorithm)
        {
            int dummyRemaining;
            return GenerateTotp(secret, out dummyRemaining, digits, period, algorithm);
        }

        // حالت ۲: حالت اصلی با خروجی تایمر (برای منوی کنسول)
        public static string GenerateTotp(string secret, out int remainingSeconds, int digits = 6, int period = 30, string algorithm = "SHA1")
        {
            long unixTime = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
            long iteration = unixTime / period;
            remainingSeconds = period - (int)(unixTime % period);

            try
            {
                byte[] key = Base32Decode(secret);
                byte[] iterationBytes = BitConverter.GetBytes(iteration);
                if (BitConverter.IsLittleEndian) Array.Reverse(iterationBytes);

                HMAC hmac;
                switch (algorithm.ToUpper())
                {
                    case "SHA256": hmac = new HMACSHA256(key); break;
                    case "SHA512": hmac = new HMACSHA512(key); break;
                    default: hmac = new HMACSHA1(key); break;
                }

                using (hmac)
                {
                    byte[] hash = hmac.ComputeHash(iterationBytes);
                    int offset = hash[hash.Length - 1] & 0xf;
                    int binary = ((hash[offset] & 0x7f) << 24) |
                                 ((hash[offset + 1] & 0xff) << 16) |
                                 ((hash[offset + 2] & 0xff) << 8) |
                                 (hash[offset + 3] & 0xff);

                    int password = binary % (int)Math.Pow(10, digits);
                    return password.ToString(new string('0', digits));
                }
            }
            catch { return new string('0', digits); }
        }

        private static byte[] Base32Decode(string base32)
        {
            const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            base32 = base32.TrimEnd('=').ToUpper().Replace(" ", "");
            if (string.IsNullOrEmpty(base32)) return new byte[0];

            int outputLength = base32.Length * 5 / 8;
            byte[] output = new byte[outputLength];
            int buffer = 0, bitsLeft = 0, index = 0;
            foreach (char c in base32)
            {
                int pos = alphabet.IndexOf(c);
                if (pos < 0) continue;
                buffer = (buffer << 5) | pos;
                bitsLeft += 5;
                if (bitsLeft >= 8)
                {
                    output[index++] = (byte)(buffer >> (bitsLeft - 8));
                    bitsLeft -= 8;
                }
            }
            return output;
        }
    }
}
