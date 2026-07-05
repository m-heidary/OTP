namespace OTP.Maui.Services;

public static class VaultPathService
{
    public static string GetVaultDirectory()
    {
#if WINDOWS
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(appData, "OTPVault", "Vaults");
#else
        return Path.Combine(FileSystem.AppDataDirectory, "OTPVault", "Vaults");
#endif
    }

    public static string SanitizeVaultName(string vaultName)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            vaultName = vaultName.Replace(c, '_');

        return vaultName.Trim();
    }

    public static string GetVaultPath(string vaultName)
    {
        return Path.Combine(GetVaultDirectory(), SanitizeVaultName(vaultName) + ".json");
    }

    public static IReadOnlyList<string> GetExistingVaultNames()
    {
        string directory = GetVaultDirectory();
        if (!Directory.Exists(directory))
            return [];

        return Directory.GetFiles(directory, "*.json")
            .Select(Path.GetFileNameWithoutExtension)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Cast<string>()
            .OrderBy(name => name)
            .ToList();
    }
}
