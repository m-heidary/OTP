using OTP.Core.Services;

namespace OTP.Maui.Services;

public sealed class AppSessionService
{
    public OtpAccountStorage? Storage { get; private set; }
    public string? VaultName { get; private set; }
    public string? VaultPath { get; private set; }

    public bool IsUnlocked => Storage?.IsUnlocked == true;

    public void SetVault(string vaultName, string vaultPath, OtpAccountStorage storage)
    {
        VaultName = vaultName;
        VaultPath = vaultPath;
        Storage = storage;
    }

    public void Lock()
    {
        Storage?.Lock();
        Storage = null;
        VaultName = null;
        VaultPath = null;
    }
}
