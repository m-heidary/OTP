using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OTP.Maui.Services;

namespace OTP.Maui.ViewModels;

public partial class SetupViewModel : ObservableObject
{
    private readonly AppSessionService _session;
    private readonly SecureClipboardService _clipboard;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    private string _recoveryKey = string.Empty;

    [ObservableProperty]
    private bool _isRecoveryVisible;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private string _vaultTitle = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    public SetupViewModel(AppSessionService session, SecureClipboardService clipboard)
    {
        _session = session;
        _clipboard = clipboard;
    }

    public void OnAppearing()
    {
        VaultTitle = _session.VaultName ?? "Vault";
        Password = string.Empty;
        ConfirmPassword = string.Empty;
        RecoveryKey = string.Empty;
        IsRecoveryVisible = false;
        StatusMessage = string.Empty;
    }

    [RelayCommand]
    private async Task CreateVaultAsync()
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

        if (Password != ConfirmPassword)
        {
            StatusMessage = "رمز عبور و تکرار آن یکسان نیست.";
            return;
        }

        if (Password.Length < 8)
        {
            StatusMessage = "رمز عبور باید حداقل ۸ کاراکتر باشد.";
            return;
        }

        try
        {
            IsBusy = true;
            RecoveryKey = await Task.Run(() => _session.Storage!.CreateNewVault(Password));
            Password = string.Empty;
            ConfirmPassword = string.Empty;
            IsRecoveryVisible = true;
            StatusMessage = "این کلید را در جای امن نگه دارید. تنها راه بازیابی در صورت فراموشی رمز است.";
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
    private async Task CopyRecoveryKeyAsync()
    {
        if (!string.IsNullOrWhiteSpace(RecoveryKey))
        {
            await _clipboard.CopyTextAsync(RecoveryKey, TimeSpan.FromMinutes(2));
            StatusMessage = "کلید بازیابی کپی شد — پس از ذخیره در جای امن، کلیپ‌بورد را پاک کنید.";
        }
    }

    [RelayCommand]
    private async Task ContinueAsync()
    {
        if (!IsRecoveryVisible)
            return;

        await Shell.Current.GoToAsync("//AccountsPage");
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
        ConfirmPassword = string.Empty;
        if (!IsRecoveryVisible)
            RecoveryKey = string.Empty;
    }
}
