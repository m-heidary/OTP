namespace OTP.Core.Models
{
    public class OTPVaultData
    {
        public int Version { get; set; } = 1;
        public string PasswordSalt { get; set; }
        public string RecoverySalt { get; set; }
        public int Iterations { get; set; } = 100000;
        public string EncryptedVaultKeyByPassword { get; set; }
        public string EncryptedVaultKeyByRecoveryKey { get; set; }
        public string EncryptedAccounts { get; set; }
    }
}
