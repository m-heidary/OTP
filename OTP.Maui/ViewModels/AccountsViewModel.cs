using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OTP.Maui.Models;
using OTP.Maui.Services;

namespace OTP.Maui.ViewModels;

public partial class AccountsViewModel : ObservableObject, IDisposable
{
    private readonly AppSessionService _session;
    private readonly SecureClipboardService _clipboard;
    private readonly IScreenSecurityService _screenSecurity;
    private readonly IBiometricVaultService _biometric;
    private IDispatcherTimer? _timer;

    [ObservableProperty]
    private ObservableCollection<OtpAccountItem> _accounts = [];

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _vaultTitle = string.Empty;

    [ObservableProperty]
    private string _copyMessage = string.Empty;

    [ObservableProperty]
    private bool _isBiometricEnabled;

    public AccountsViewModel(
        AppSessionService session,
        SecureClipboardService clipboard,
        IScreenSecurityService screenSecurity,
        IBiometricVaultService biometric)
    {
        _session = session;
        _clipboard = clipboard;
        _screenSecurity = screenSecurity;
        _biometric = biometric;
    }

    public async void OnAppearing()
    {
        if (!_session.IsUnlocked)
        {
            _ = Shell.Current.GoToAsync("//VaultListPage");
            return;
        }

        VaultTitle = _session.VaultName ?? "Vault";
        IsBiometricEnabled = await _biometric.IsEnabledForVaultAsync(VaultTitle);
        LoadAccounts();
        _screenSecurity.EnableSecureDisplay();
        StartTimer();
    }

    public void OnDisappearing()
    {
        StopTimer();
        _screenSecurity.DisableSecureDisplay();
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    private void LoadAccounts()
    {
        if (_session.Storage is null)
            return;

        var items = _session.Storage.GetAccounts()
            .OrderBy(a => a.GetDisplayName())
            .ThenBy(a => a.AccountName)
            .Select(a =>
            {
                var item = new OtpAccountItem { Account = a };
                item.Refresh();
                return item;
            })
            .ToList();

        Accounts = new ObservableCollection<OtpAccountItem>(items);
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        if (_session.Storage is null)
            return;

        IEnumerable<OtpAccountItem> query = _session.Storage.GetAccounts()
            .OrderBy(a => a.GetDisplayName())
            .ThenBy(a => a.AccountName)
            .Select(a =>
            {
                var item = new OtpAccountItem { Account = a };
                item.Refresh();
                return item;
            });

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            query = query.Where(i =>
                i.DisplayName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                i.AccountName.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
        }

        Accounts = new ObservableCollection<OtpAccountItem>(query);
    }

    private void StartTimer()
    {
        StopTimer();
        _timer = Application.Current!.Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (_, _) => RefreshCodes();
        _timer.Start();
    }

    private void StopTimer()
    {
        if (_timer is null)
            return;

        _timer.Stop();
        _timer.Tick -= (_, _) => RefreshCodes();
        _timer = null;
    }

    private void RefreshCodes()
    {
        foreach (var item in Accounts)
            item.Refresh();
    }

    [RelayCommand]
    private async Task CopyOtpAsync(OtpAccountItem item)
    {
        if (item is null)
            return;

        await _clipboard.CopyOtpAsync(item.OtpCode);
        CopyMessage = $"کد {item.DisplayName} کپی شد — تا ۳۰ ثانیه دیگر از کلیپ‌بورد پاک می‌شود.";
    }

    [RelayCommand]
    private async Task AddAccountAsync()
    {
        await Shell.Current.GoToAsync("AddAccountPage");
    }

    [RelayCommand]
    private async Task DeleteAccountAsync(OtpAccountItem item)
    {
        if (item is null || _session.Storage is null)
            return;

        bool confirm = await Shell.Current.DisplayAlert(
            "حذف حساب",
            $"آیا «{item.DisplayName}» حذف شود؟",
            "حذف",
            "انصراف");

        if (!confirm)
            return;

        _session.Storage.DeleteAccount(item.Account.Id);
        LoadAccounts();
    }

    [RelayCommand]
    private async Task LockAsync()
    {
        _session.Lock();
        await Shell.Current.GoToAsync("//VaultListPage");
    }

    [RelayCommand]
    private async Task DisableBiometricAsync()
    {
        if (string.IsNullOrWhiteSpace(VaultTitle))
            return;

        bool confirm = await Shell.Current.DisplayAlert(
            "غیرفعال‌سازی اثر انگشت",
            "آیا اثر انگشت / Windows Hello برای این والت غیرفعال شود؟",
            "بله",
            "انصراف");

        if (!confirm)
            return;

        await _biometric.DisableForVaultAsync(VaultTitle);
        IsBiometricEnabled = false;
        CopyMessage = "ورود بیومتریک غیرفعال شد.";
    }

    public void Dispose()
    {
        StopTimer();
        GC.SuppressFinalize(this);
    }
}
