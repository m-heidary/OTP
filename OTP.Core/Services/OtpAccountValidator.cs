using OTP.Core.Models;
using System;

namespace OTP.Core.Services
{
    public static class OTPAccountValidator
    {
        public static void ValidateForSave(OTPAccount account)
        {
            if (account == null)
                throw new ArgumentNullException("account");

            // بررسی فیلدها (در نسخه جدید از SiteName یا Issuer استفاده می‌کنیم)
            if (string.IsNullOrWhiteSpace(account.SiteName) && string.IsNullOrWhiteSpace(account.Issuer))
                throw new InvalidOperationException("Site name or Issuer is required.");

            if (string.IsNullOrWhiteSpace(account.Secret))
                throw new InvalidOperationException("Secret is required.");

            if (string.IsNullOrWhiteSpace(account.Algorithm))
                account.Algorithm = "SHA1";

            string algorithm = account.Algorithm.Trim().ToUpperInvariant();

            if (algorithm != "SHA1" && algorithm != "SHA256" && algorithm != "SHA512")
                throw new InvalidOperationException("Unsupported algorithm.");

            if (account.Digits <= 0)
                account.Digits = 6;

            if (account.Digits != 6 && account.Digits != 8)
                throw new InvalidOperationException("Digits must be 6 or 8.");

            if (account.Period <= 0)
                account.Period = 30;

            if (account.Period < 10 || account.Period > 120)
                throw new InvalidOperationException("Period must be between 10 and 120 seconds.");

            // این فراخوانی اکنون به دلیل Overload اول در TotpGenerator بدون خطا انجام می‌شود
            TotpGenerator.GenerateTotp(
                account.Secret,
                account.Digits,
                account.Period,
                account.Algorithm);
        }
    }
}
