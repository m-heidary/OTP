using CommunityToolkit.Mvvm.ComponentModel;
using OTP.Core.Models;
using OTP.Core.Services;

namespace OTP.Maui.Models;

public partial class OtpAccountItem : ObservableObject
{
    public OTPAccount Account { get; init; } = new();

    public string DisplayName => Account.GetDisplayName();
    public string AccountName => Account.AccountName;
    public string Initials => GetInitials(DisplayName);

    [ObservableProperty]
    private string _otpCode = "------";

    [ObservableProperty]
    private string _formattedOtpCode = "------";

    [ObservableProperty]
    private int _remainingSeconds;

    [ObservableProperty]
    private double _progress;

    [ObservableProperty]
    private Color _progressColor = Colors.Cyan;

    public void Refresh()
    {
        string code = TotpGenerator.GenerateTotp(
            Account.Secret,
            out int remaining,
            Account.Digits,
            Account.Period,
            Account.Algorithm);

        OtpCode = code;
        FormattedOtpCode = FormatOtpCode(code);
        RemainingSeconds = remaining;
        Progress = Account.Period > 0 ? (double)remaining / Account.Period : 0;
        ProgressColor = remaining switch
        {
            < 6 => Color.FromArgb("#F85149"),
            < 15 => Color.FromArgb("#D29922"),
            _ => Color.FromArgb("#3FB950")
        };
    }

    private static string FormatOtpCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return string.Empty;

        return code.Length switch
        {
            6 => $"{code[..3]} {code[3..]}",
            8 => $"{code[..4]} {code[4..]}",
            _ => code
        };
    }

    private static string GetInitials(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "?";

        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2)
            return $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[1][0])}";

        return char.ToUpperInvariant(name[0]).ToString();
    }
}
