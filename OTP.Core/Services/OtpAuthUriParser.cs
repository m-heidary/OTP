using OTP.Core.Models;
using System;
using System.Collections.Generic;

namespace OTP.Core
{
    public static class OTPAuthUriParser
    {
        public static OTPAccount Parse(string uriText)
        {
            if (string.IsNullOrWhiteSpace(uriText))
                throw new ArgumentException("URI cannot be empty.", "uriText");

            Uri uri = new Uri(uriText);

            if (!string.Equals(uri.Scheme, "OTPauth", StringComparison.OrdinalIgnoreCase))
                throw new FormatException("Invalid OTP URI scheme.");

            if (!string.Equals(uri.Host, "tOTP", StringComparison.OrdinalIgnoreCase))
                throw new NotSupportedException("Only TOTP is supported.");

            string label = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'));

            string issuerFromLabel = string.Empty;
            string accountName = label;

            int separatorIndex = label.IndexOf(':');

            if (separatorIndex >= 0)
            {
                issuerFromLabel = label.Substring(0, separatorIndex);
                accountName = label.Substring(separatorIndex + 1);
            }

            Dictionary<string, string> query = ParseQueryString(uri.Query);

            string secret;

            if (!query.TryGetValue("secret", out secret) || string.IsNullOrWhiteSpace(secret))
                throw new FormatException("Missing secret.");

            string issuer;

            if (!query.TryGetValue("issuer", out issuer) || string.IsNullOrWhiteSpace(issuer))
                issuer = issuerFromLabel;

            string algorithm;

            if (!query.TryGetValue("algorithm", out algorithm) || string.IsNullOrWhiteSpace(algorithm))
                algorithm = "SHA1";

            int digits = 6;
            string digitsText;

            if (query.TryGetValue("digits", out digitsText))
                int.TryParse(digitsText, out digits);

            if (digits <= 0)
                digits = 6;

            int period = 30;
            string periodText;

            if (query.TryGetValue("period", out periodText))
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
            Dictionary<string, string> result = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);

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
                    key = pair.Substring(0, equalsIndex);
                    value = pair.Substring(equalsIndex + 1);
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
}
