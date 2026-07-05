using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OTP.Core;
using OTP.Core.Models;
using OTP.Maui.Services;

namespace OTP.Maui.ViewModels;

public partial class AddAccountViewModel : ObservableObject
{
    private readonly AppSessionService _session;

    [ObservableProperty]
    private string _issuer = string.Empty;

    [ObservableProperty]
    private string _accountName = string.Empty;

    [ObservableProperty]
    private string _secret = string.Empty;

    [ObservableProperty]
    private string _otpAuthUri = string.Empty;

    [ObservableProperty]
    private string _selectedAlgorithm = "SHA1";

    [ObservableProperty]
    private int _selectedDigits = 6;

    [ObservableProperty]
    private string _periodText = "30";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    public IReadOnlyList<string> Algorithms { get; } = ["SHA1", "SHA256", "SHA512"];
    public IReadOnlyList<int> DigitOptions { get; } = [6, 8];

    public AddAccountViewModel(AppSessionService session)
    {
        _session = session;
    }

    public void ApplyScannedUri(string uri)
    {
        OtpAuthUri = uri;
        ParseUri();
    }

    [RelayCommand]
    private async Task ScanQrAsync()
    {
        await Shell.Current.GoToAsync(nameof(Pages.QrScanPage));
    }

    [RelayCommand]
    private void ParseUri()
    {
        if (string.IsNullOrWhiteSpace(OtpAuthUri))
            return;

        try
        {
            OTPAccount account = OTPAuthUriParser.Parse(OtpAuthUri.Trim());
            Issuer = account.Issuer;
            AccountName = account.AccountName;
            Secret = account.Secret;
            SelectedAlgorithm = account.Algorithm;
            SelectedDigits = account.Digits;
            PeriodText = account.Period.ToString();
            StatusMessage = "لینک otpauth با موفقیت خوانده شد.";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (_session.Storage is null || !_session.IsUnlocked)
        {
            await Shell.Current.GoToAsync("//VaultListPage");
            return;
        }

        try
        {
            IsBusy = true;
            if (!int.TryParse(PeriodText, out int period) || period is < 10 or > 120)
                throw new InvalidOperationException("Period must be between 10 and 120 seconds.");

            var account = new OTPAccount
            {
                Id = Guid.NewGuid(),
                SiteName = Issuer,
                Issuer = Issuer,
                AccountName = AccountName,
                Secret = Secret.Replace(" ", "").ToUpperInvariant(),
                Algorithm = SelectedAlgorithm,
                Digits = SelectedDigits,
                Period = period
            };

            await Task.Run(() => _session.Storage.AddAccount(account));
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    public void ClearSensitiveData()
    {
        Secret = string.Empty;
        OtpAuthUri = string.Empty;
    }
}
