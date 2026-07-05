using Plugin.Maui.Biometric;

namespace OTP.Maui.Services;

public sealed class BiometricVaultService : IBiometricVaultService
{
    private static string EnabledKey(string vaultName) => $"bio_enabled_{vaultName}";
    private static string PasswordKey(string vaultName) => $"bio_pwd_{vaultName}";

    public async Task<bool> IsHardwareAvailableAsync()
    {
        try
        {
            var status = await BiometricAuthenticationService.Default.GetAuthenticationStatusAsync();
            return status == BiometricHwStatus.Success;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> IsEnabledForVaultAsync(string vaultName)
    {
        if (string.IsNullOrWhiteSpace(vaultName))
            return false;

        string flag = await SecureStorage.Default.GetAsync(EnabledKey(vaultName)) ?? "0";
        return flag == "1" && await SecureStorage.Default.GetAsync(PasswordKey(vaultName)) is not null;
    }

    public async Task EnableForVaultAsync(string vaultName, string masterPassword)
    {
        if (string.IsNullOrWhiteSpace(vaultName) || string.IsNullOrWhiteSpace(masterPassword))
            throw new ArgumentException("Vault name and password are required.");

        if (!await AuthenticateAsync("فعال‌سازی اثر انگشت", "برای ذخیره امن رمز، احراز هویت کنید."))
            throw new InvalidOperationException("احراز هویت بیومتریک ناموفق بود.");

        await SecureStorage.Default.SetAsync(PasswordKey(vaultName), masterPassword);
        await SecureStorage.Default.SetAsync(EnabledKey(vaultName), "1");
    }

    public async Task DisableForVaultAsync(string vaultName)
    {
        SecureStorage.Default.Remove(PasswordKey(vaultName));
        SecureStorage.Default.Remove(EnabledKey(vaultName));
        await Task.CompletedTask;
    }

    public async Task<string?> TryGetPasswordAsync(string vaultName)
    {
        if (string.IsNullOrWhiteSpace(vaultName))
            return null;

        if (!await IsEnabledForVaultAsync(vaultName))
            return null;

        if (!await AuthenticateAsync("باز کردن OTP Vault", $"باز کردن والت «{vaultName}»"))
            return null;

        return await SecureStorage.Default.GetAsync(PasswordKey(vaultName));
    }

    private static async Task<bool> AuthenticateAsync(string title, string description)
    {
        try
        {
            var request = new AuthenticationRequest
            {
                Title = title,
                Description = description,
                AllowPasswordAuth = true,
                AuthStrength = AuthenticatorStrength.Strong
            };

            var result = await BiometricAuthenticationService.Default.AuthenticateAsync(
                request,
                CancellationToken.None);

            return result.Status == BiometricResponseStatus.Success;
        }
        catch
        {
            return false;
        }
    }
}
