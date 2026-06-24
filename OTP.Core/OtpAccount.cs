using System;

namespace OTP.Core
{
    public class OtpAccount
    {
        public Guid Id { get; set; }

        public string SiteName { get; set; }

        public string Issuer { get; set; }

        public string AccountName { get; set; }

        public string Secret { get; set; }

        public string Algorithm { get; set; }

        public int Digits { get; set; }

        public int Period { get; set; }

        public OtpAccount()
        {
            Id = Guid.NewGuid();
            SiteName = string.Empty;
            Issuer = string.Empty;
            AccountName = string.Empty;
            Secret = string.Empty;
            Algorithm = "SHA1";
            Digits = 6;
            Period = 30;
        }
    }
}
