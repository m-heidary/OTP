using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OTP.Maui.Services;

namespace OTP.Maui.ViewModels;

public partial class UnlockViewModel : ObservableObject
{
    private readonly AppSessionService _session;
    private readonly IBiometricVaultService _biometric;
    private int _attempts;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _recoveryKey = string.Empty;

    [ObservableProperty]
    private bool _showRecovery;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private string _vaultTitle = string.Empty;

    [ObservableProperty]
    private bool _isBiometricAvailable;

    [ObservableProperty]
    private bool _isBiometricEnabled;

    [ObservableProperty]
    private bool _enableBiometricOnSuccess;

    public UnlockViewModel(AppSessionService session, IBiometricVaultService biometric)
    {
        _session = session;
        _biometric = biometric;
    }

    public async void OnAppearing()
    {
        VaultTitle = _session.VaultName ?? "Vault";
        Password = string.Empty;
        RecoveryKey = string.Empty;
        ShowRecovery = false;
        StatusMessage = string.Empty;
        EnableBiometricOnSuccess = false;
        _attempts = 0;

        IsBiometricAvailable = await _biometric.IsHardwareAvailableAsync();
        IsBiometricEnabled = IsBiometricAvailable &&
            await _biometric.IsEnabledForVaultAsync(VaultTitle);
    }

    [RelayCommand]
    private async Task UnlockAsync()
    {
        if (_session.Storage is null)
        {
            await Shell.Current.GoToAsync("//VaultListPage");
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            StatusMessage = "رمز عبور را وارد کنید.";
            return;
        }

        string password = Password;
        if (_session.Storage.Unlock(password))
        {
            await TryEnableBiometricAsync(password);
            Password = string.Empty;
            await Shell.Current.GoToAsync("//AccountsPage");
            return;
        }

        _attempts++;
        Password = string.Empty;
        StatusMessage = $"رمز اشتباه است ({_attempts}/5)";

        if (_attempts >= 5)
        {
            ShowRecovery = true;
            StatusMessage = "تعداد تلاش‌ها تمام شد. از کلید بازیابی استفاده کنید.";
        }
    }

    [RelayCommand]
    private async Task BiometricUnlockAsync()
    {
        if (_session.Storage is null || string.IsNullOrWhiteSpace(VaultTitle))
        {
            await Shell.Current.GoToAsync("//VaultListPage");
            return;
        }

        string? password = await _biometric.TryGetPasswordAsync(VaultTitle);
        if (password is null)
        {
            StatusMessage = "احراز هویت بیومتریک ناموفق بود.";
            return;
        }

        if (_session.Storage.Unlock(password))
        {
            StatusMessage = string.Empty;
            await Shell.Current.GoToAsync("//AccountsPage");
            return;
        }

        await _biometric.DisableForVaultAsync(VaultTitle);
        IsBiometricEnabled = false;
        StatusMessage = "رمز ذخیره‌شده نامعتبر است. دوباره با رمز عبور وارد شوید.";
    }

    [RelayCommand]
    private async Task UnlockWithRecoveryAsync()
    {
        if (_session.Storage is null)
        {
            await Shell.Current.GoToAsync("//VaultListPage");
            return;
        }

        if (string.IsNullOrWhiteSpace(RecoveryKey))
        {
            StatusMessage = "کلید بازیابی را وارد کنید.";
            return;
        }

        if (_session.Storage.UnlockByRecoveryKey(RecoveryKey))
        {
            RecoveryKey = string.Empty;
            await Shell.Current.GoToAsync("//AccountsPage");
            return;
        }

        StatusMessage = "کلید بازیابی نامعتبر است.";
        RecoveryKey = string.Empty;
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        _session.Lock();
        await Shell.Current.GoToAsync("//VaultListPage");
    }

    public void ClearSensitiveData()
    {
        Password = string.Empty;
        RecoveryKey = string.Empty;
    }

    private async Task TryEnableBiometricAsync(string password)
    {
        if (!EnableBiometricOnSuccess || !IsBiometricAvailable || string.IsNullOrWhiteSpace(VaultTitle))
            return;

        try
        {
            await _biometric.EnableForVaultAsync(VaultTitle, password);
            IsBiometricEnabled = true;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }
}
