using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json;
using OTP.Core.Models;

namespace OTP.Core.Services
{
    public class OtpAccountStorage
    {
        private readonly string _filePath;
        private VaultData _currentVault;
        private List<OTPAccount> _accounts = new List<OTPAccount>();
        private byte[] _vaultKey;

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

            _accounts = new List<OTPAccount>();
            SaveVault();

            IsUnlocked = true;
            return recoveryKey;
        }

        public bool Unlock(string masterPassword)
        {
            try
            {
                LoadVault();

                byte[] passwordSaltBytes = Convert.FromBase64String(_currentVault.PasswordSalt);
                byte[] passwordDerivedKey = VaultCryptoService.DeriveKey(masterPassword, passwordSaltBytes, 10000);

                _vaultKey = VaultCryptoService.DecryptBytes(_currentVault.EncryptedVaultKeyByPassword, passwordDerivedKey);

                LoadAccounts();
                IsUnlocked = true;
                return true;
            }
            catch
            {
                IsUnlocked = false;
                return false;
            }
        }

        public bool UnlockByRecoveryKey(string recoveryKey)
        {
            try
            {
                LoadVault();

                byte[] recoverySaltBytes = Convert.FromBase64String(_currentVault.RecoveryKeySalt);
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
                return false;
            }
        }

        public List<OTPAccount> GetAccounts()
        {
            EnsureUnlocked();
            return _accounts.ToList();
        }

        public void AddAccount(OTPAccount account)
        {
            EnsureUnlocked();

            if (account == null)
                throw new ArgumentNullException(nameof(account));

            if (account.Id == Guid.Empty)
                account.Id = Guid.NewGuid();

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
            _currentVault = JsonConvert.DeserializeObject<VaultData>(json);

            if (_currentVault == null)
                throw new InvalidOperationException("Vault data is invalid or corrupted.");
        }

        private void SaveVault()
        {
            string directory = Path.GetDirectoryName(_filePath);

            if (string.IsNullOrWhiteSpace(directory))
                throw new InvalidOperationException("Vault directory path is invalid.");

            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            string json = JsonConvert.SerializeObject(_currentVault, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }

        private void LoadAccounts()
        {
            string json = VaultCryptoService.DecryptString(_currentVault.EncryptedAccounts, _vaultKey);
            _accounts = JsonConvert.DeserializeObject<List<OTPAccount>>(json) ?? new List<OTPAccount>();
        }

        private void SaveAccounts()
        {
            string json = JsonConvert.SerializeObject(_accounts, Formatting.Indented);
            _currentVault.EncryptedAccounts = VaultCryptoService.EncryptString(json, _vaultKey);
            SaveVault();
        }

        private void EnsureUnlocked()
        {
            if (!IsUnlocked)
                throw new InvalidOperationException("Vault is locked.");
        }

        private string GenerateRecoveryKey()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            char[] result = new char[16];
            byte[] randomBytes = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            for (int i = 0; i < result.Length; i++)
            {
                result[i] = chars[randomBytes[i] % chars.Length];
            }

            string raw = new string(result);
            return string.Join("-", Enumerable.Range(0, 4).Select(i => raw.Substring(i * 4, 4)));
        }

        private string NormalizeRecoveryKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return string.Empty;

            return key.Replace("-", "").Replace(" ", "").Trim().ToUpperInvariant();
        }

        private class VaultData
        {
            public string PasswordSalt { get; set; }
            public string RecoveryKeySalt { get; set; }
            public string EncryptedVaultKeyByPassword { get; set; }
            public string EncryptedVaultKeyByRecoveryKey { get; set; }
            public string EncryptedAccounts { get; set; }
        }
    }
}
