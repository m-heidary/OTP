using Newtonsoft.Json;
using OTP.Core;
using System;
using System.Collections.Generic;
using System.IO;

namespace Otp.Core
{
    public class OtpAccountStorage
    {
        private readonly string _filePath;

        public OtpAccountStorage(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty.", "filePath");

            _filePath = filePath;
        }

        public List<OtpAccount> Load()
        {
            if (!File.Exists(_filePath))
                return new List<OtpAccount>();

            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<OtpAccount>();

            List<OtpAccount> accounts = JsonConvert.DeserializeObject<List<OtpAccount>>(json);

            return accounts ?? new List<OtpAccount>();
        }

        public void Save(List<OtpAccount> accounts)
        {
            if (accounts == null)
                throw new ArgumentNullException("accounts");

            string directory = Path.GetDirectoryName(_filePath);

            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            string json = JsonConvert.SerializeObject(accounts, Formatting.Indented);

            File.WriteAllText(_filePath, json);
        }

        public void Add(OtpAccount account)
        {
            if (account == null)
                throw new ArgumentNullException("account");

            List<OtpAccount> accounts = Load();

            if (account.Id == Guid.Empty)
                account.Id = Guid.NewGuid();

            accounts.Add(account);

            Save(accounts);
        }

        public void Delete(Guid id)
        {
            List<OtpAccount> accounts = Load();

            accounts.RemoveAll(x => x.Id == id);

            Save(accounts);
        }
    }
}
