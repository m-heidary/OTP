namespace OTP.Maui.Services;

public interface IBiometricVaultService
{
    Task<bool> IsHardwareAvailableAsync();
    Task<bool> IsEnabledForVaultAsync(string vaultName);
    Task EnableForVaultAsync(string vaultName, string masterPassword);
    Task DisableForVaultAsync(string vaultName);
    Task<string?> TryGetPasswordAsync(string vaultName);
}
