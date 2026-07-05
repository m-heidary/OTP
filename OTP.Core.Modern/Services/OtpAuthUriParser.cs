using OTP.Core.Models;

namespace OTP.Core;

public static class OTPAuthUriParser
{
    public static OTPAccount Parse(string uriText)
    {
        if (string.IsNullOrWhiteSpace(uriText))
            throw new ArgumentException("URI cannot be empty.", nameof(uriText));

        Uri uri = new(uriText);

        if (!string.Equals(uri.Scheme, "otpauth", StringComparison.OrdinalIgnoreCase))
            throw new FormatException("Invalid OTP URI scheme.");

        if (!string.Equals(uri.Host, "totp", StringComparison.OrdinalIgnoreCase))
            throw new NotSupportedException("Only TOTP is supported.");

        string label = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'));

        string issuerFromLabel = string.Empty;
        string accountName = label;

        int separatorIndex = label.IndexOf(':');
        if (separatorIndex >= 0)
        {
            issuerFromLabel = label[..separatorIndex];
            accountName = label[(separatorIndex + 1)..];
        }

        Dictionary<string, string> query = ParseQueryString(uri.Query);

        if (!query.TryGetValue("secret", out string? secret) || string.IsNullOrWhiteSpace(secret))
            throw new FormatException("Missing secret.");

        if (!query.TryGetValue("issuer", out string? issuer) || string.IsNullOrWhiteSpace(issuer))
            issuer = issuerFromLabel;

        if (!query.TryGetValue("algorithm", out string? algorithm) || string.IsNullOrWhiteSpace(algorithm))
            algorithm = "SHA1";

        int digits = 6;
        if (query.TryGetValue("digits", out string? digitsText))
            int.TryParse(digitsText, out digits);

        if (digits <= 0)
            digits = 6;

        int period = 30;
        if (query.TryGetValue("period", out string? periodText))
            int.TryParse(periodText, out period);

        if (period <= 0)
            period = 30;

        return new OTPAccount
        {
            SiteName = string.IsNullOrWhiteSpace(issuer) ? accountName : issuer,
            Issuer = issuer ?? string.Empty,
            AccountName = accountName ?? string.Empty,
            Secret = secret,
            Algorithm = algorithm,
            Digits = digits,
            Period = period
        };
    }

    private static Dictionary<string, string> ParseQueryString(string query)
    {
        Dictionary<string, string> result = new(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrEmpty(query))
            return result;

        string trimmed = query.TrimStart('?');
        string[] pairs = trimmed.Split('&');

        foreach (string pair in pairs)
        {
            if (string.IsNullOrWhiteSpace(pair))
                continue;

            int equalsIndex = pair.IndexOf('=');
            string key;
            string value;

            if (equalsIndex >= 0)
            {
                key = pair[..equalsIndex];
                value = pair[(equalsIndex + 1)..];
            }
            else
            {
                key = pair;
                value = string.Empty;
            }

            key = Uri.UnescapeDataString(key.Replace("+", " "));
            value = Uri.UnescapeDataString(value.Replace("+", " "));
            result[key] = value;
        }

        return result;
    }
}
