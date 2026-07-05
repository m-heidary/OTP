namespace OTP.Core.Models;

public class OTPAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Issuer { get; set; } = string.Empty;
    public string SiteName { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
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
