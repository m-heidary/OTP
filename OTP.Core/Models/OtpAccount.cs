using System;

namespace OTP.Core.Models
{
    public class OTPAccount
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Issuer { get; set; }
        public string SiteName { get; set; }
        public string AccountName { get; set; }
        public string Secret { get; set; }
        public string Algorithm { get; set; } = "SHA1";
        public int Digits { get; set; } = 6;
        public int Period { get; set; } = 30;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public string GetDisplayName()
        {
            string display = !string.IsNullOrWhiteSpace(SiteName) ? SiteName : Issuer;
            return string.IsNullOrWhiteSpace(display) ? "Unknown" : display;
        }
    }
}
