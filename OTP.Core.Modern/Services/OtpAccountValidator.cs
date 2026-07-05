using OTP.Core.Models;

namespace OTP.Core.Services;

public static class OTPAccountValidator
{
    public static void ValidateForSave(OTPAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);

        if (string.IsNullOrWhiteSpace(account.SiteName) && string.IsNullOrWhiteSpace(account.Issuer))
            throw new InvalidOperationException("Site name or Issuer is required.");

        if (string.IsNullOrWhiteSpace(account.Secret))
            throw new InvalidOperationException("Secret is required.");

        if (string.IsNullOrWhiteSpace(account.Algorithm))
            account.Algorithm = "SHA1";

        string algorithm = account.Algorithm.Trim().ToUpperInvariant();
        if (algorithm is not ("SHA1" or "SHA256" or "SHA512"))
            throw new InvalidOperationException("Unsupported algorithm.");

        if (account.Digits <= 0)
            account.Digits = 6;

        if (account.Digits is not (6 or 8))
            throw new InvalidOperationException("Digits must be 6 or 8.");

        if (account.Period <= 0)
            account.Period = 30;

        if (account.Period is < 10 or > 120)
            throw new InvalidOperationException("Period must be between 10 and 120 seconds.");

        TotpGenerator.GenerateTotp(account.Secret, account.Digits, account.Period, account.Algorithm);
    }
}
