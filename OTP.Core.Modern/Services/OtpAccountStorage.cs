using Newtonsoft.Json;
using OTP.Core.Models;
using System.Security.Cryptography;

namespace OTP.Core.Services;

public class OtpAccountStorage
{
    private readonly string _filePath;
    private VaultData? _currentVault;
    private List<OTPAccount> _accounts = [];
    private byte[]? _vaultKey;

    public bool VaultExists => File.Exists(_filePath);
    public bool IsUnlocked { get; private set; }

    public OtpAccountStorage(string filePath)
    {
        _filePath = filePath;
    }

    public string CreateNewVault(string masterPassword)
    {
        if (string.IsNullOrWhiteSpace(masterPassword))
            throw new ArgumentException("Master password cannot be empty.", nameof(masterPassword));

        string recoveryKey = GenerateRecoveryKey();

        byte[] passwordSaltBytes = VaultCryptoService.GenerateRandomBytes(16);
        byte[] recoverySaltBytes = VaultCryptoService.GenerateRandomBytes(16);

        string passwordSalt = Convert.ToBase64String(passwordSaltBytes);
        string recoverySalt = Convert.ToBase64String(recoverySaltBytes);

        _vaultKey = VaultCryptoService.GenerateRandomBytes(32);

        byte[] passwordDerivedKey = VaultCryptoService.DeriveKey(masterPassword, passwordSaltBytes, 10000);
        byte[] recoveryDerivedKey = VaultCryptoService.DeriveKey(NormalizeRecoveryKey(recoveryKey), recoverySaltBytes, 10000);

        _currentVault = new VaultData
        {
            PasswordSalt = passwordSalt,
            RecoveryKeySalt = recoverySalt,
            EncryptedVaultKeyByPassword = VaultCryptoService.EncryptBytes(_vaultKey, passwordDerivedKey),
            EncryptedVaultKeyByRecoveryKey = VaultCryptoService.EncryptBytes(_vaultKey, recoveryDerivedKey),
            EncryptedAccounts = VaultCryptoService.EncryptString("[]", _vaultKey)
        };

        _accounts = [];
        SaveVault();

        IsUnlocked = true;
        return recoveryKey;
    }

    public bool Unlock(string masterPassword)
    {
        try
        {
            LoadVault();

            byte[] passwordSaltBytes = Convert.FromBase64String(_currentVault!.PasswordSalt);
            byte[] passwordDerivedKey = VaultCryptoService.DeriveKey(masterPassword, passwordSaltBytes, 10000);

            _vaultKey = VaultCryptoService.DecryptBytes(_currentVault.EncryptedVaultKeyByPassword, passwordDerivedKey);

            LoadAccounts();
            IsUnlocked = true;
            return true;
        }
        catch
        {
            IsUnlocked = false;
            _vaultKey = null;
            return false;
        }
    }

    public bool UnlockByRecoveryKey(string recoveryKey)
    {
        try
        {
            LoadVault();

            byte[] recoverySaltBytes = Convert.FromBase64String(_currentVault!.RecoveryKeySalt);
            byte[] recoveryDerivedKey = VaultCryptoService.DeriveKey(
                NormalizeRecoveryKey(recoveryKey),
                recoverySaltBytes,
                10000);

            _vaultKey = VaultCryptoService.DecryptBytes(_currentVault.EncryptedVaultKeyByRecoveryKey, recoveryDerivedKey);

            LoadAccounts();
            IsUnlocked = true;
            return true;
        }
        catch
        {
            IsUnlocked = false;
            _vaultKey = null;
            return false;
        }
    }

    public void Lock()
    {
        IsUnlocked = false;
        _vaultKey = null;
        _accounts = [];
    }

    public List<OTPAccount> GetAccounts()
    {
        EnsureUnlocked();
        return _accounts.ToList();
    }

    public void AddAccount(OTPAccount account)
    {
        EnsureUnlocked();

        ArgumentNullException.ThrowIfNull(account);

        if (account.Id == Guid.Empty)
            account.Id = Guid.NewGuid();

        OTPAccountValidator.ValidateForSave(account);
        _accounts.Add(account);
        SaveAccounts();
    }

    public void DeleteAccount(Guid id)
    {
        EnsureUnlocked();
        _accounts.RemoveAll(a => a.Id == id);
        SaveAccounts();
    }

    private void LoadVault()
    {
        if (!VaultExists)
            throw new FileNotFoundException("Vault file not found.", _filePath);

        string json = File.ReadAllText(_filePath);
        _currentVault = JsonConvert.DeserializeObject<VaultData>(json)
            ?? throw new InvalidOperationException("Vault data is invalid or corrupted.");
    }

    private void SaveVault()
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (string.IsNullOrWhiteSpace(directory))
            throw new InvalidOperationException("Vault directory path is invalid.");

        Directory.CreateDirectory(directory);

        string json = JsonConvert.SerializeObject(_currentVault, Formatting.Indented);
        File.WriteAllText(_filePath, json);
    }

    private void LoadAccounts()
    {
        string json = VaultCryptoService.DecryptString(_currentVault!.EncryptedAccounts, _vaultKey!);
        _accounts = JsonConvert.DeserializeObject<List<OTPAccount>>(json) ?? [];
    }

    private void SaveAccounts()
    {
        string json = JsonConvert.SerializeObject(_accounts, Formatting.Indented);
        _currentVault!.EncryptedAccounts = VaultCryptoService.EncryptString(json, _vaultKey!);
        SaveVault();
    }

    private void EnsureUnlocked()
    {
        if (!IsUnlocked)
            throw new InvalidOperationException("Vault is locked.");
    }

    private static string GenerateRecoveryKey()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        char[] result = new char[16];
        byte[] randomBytes = new byte[16];
        RandomNumberGenerator.Fill(randomBytes);

        for (int i = 0; i < result.Length; i++)
            result[i] = chars[randomBytes[i] % chars.Length];

        string raw = new string(result);
        return string.Join("-", Enumerable.Range(0, 4).Select(i => raw.Substring(i * 4, 4)));
    }

    private static string NormalizeRecoveryKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return string.Empty;

        return key.Replace("-", "").Replace(" ", "").Trim().ToUpperInvariant();
    }

    private class VaultData
    {
        public string PasswordSalt { get; set; } = string.Empty;
        public string RecoveryKeySalt { get; set; } = string.Empty;
        public string EncryptedVaultKeyByPassword { get; set; } = string.Empty;
        public string EncryptedVaultKeyByRecoveryKey { get; set; } = string.Empty;
        public string EncryptedAccounts { get; set; } = string.Empty;
    }
}
