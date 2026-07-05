using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OTP.Core.Services;
using OTP.Maui.Services;

namespace OTP.Maui.ViewModels;

public partial class VaultListViewModel : ObservableObject
{
    private readonly AppSessionService _session;

    [ObservableProperty]
    private List<string> _vaults = [];

    [ObservableProperty]
    private string _newVaultName = string.Empty;

    public VaultListViewModel(AppSessionService session)
    {
        _session = session;
    }

    public void LoadVaults()
    {
        Vaults = VaultPathService.GetExistingVaultNames().ToList();
    }

    [RelayCommand]
    private async Task SelectVaultAsync(string vaultName)
    {
        if (string.IsNullOrWhiteSpace(vaultName))
            return;

        _session.Lock();
        string path = VaultPathService.GetVaultPath(vaultName);
        var storage = new OtpAccountStorage(path);
        _session.SetVault(vaultName, path, storage);

        string route = storage.VaultExists ? "//UnlockPage" : "//SetupPage";
        await Shell.Current.GoToAsync(route);
    }

    [RelayCommand]
    private async Task CreateVaultAsync()
    {
        string name = VaultPathService.SanitizeVaultName(NewVaultName);
        if (string.IsNullOrWhiteSpace(name))
        {
            await Shell.Current.DisplayAlert("خطا", "نام والت را وارد کنید.", "باشه");
            return;
        }

        string path = VaultPathService.GetVaultPath(name);
        if (File.Exists(path))
        {
            await Shell.Current.DisplayAlert("خطا", "والتی با این نام وجود دارد.", "باشه");
            return;
        }

        _session.Lock();
        var storage = new OtpAccountStorage(path);
        _session.SetVault(name, path, storage);
        NewVaultName = string.Empty;

        await Shell.Current.GoToAsync("//SetupPage");
    }
}
