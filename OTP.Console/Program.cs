using Otp.Core;
using OTP.Core;
using System;
using System.Collections.Generic;
using System.IO;

namespace Otp.ConsoleApp
{
    internal class Program
    {
        private static OtpAccountStorage _storage;

        private static void Main(string[] args)
        {
            Console.Title = "OTP Vault - .NET Framework 4.8";

            string dataDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "OtpVault");

            string filePath = Path.Combine(dataDirectory, "accounts.json");

            _storage = new OtpAccountStorage(filePath);

            RunMenu();
        }

        private static void RunMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("OTP Vault");
                Console.WriteLine("---------");
                Console.WriteLine();
                Console.WriteLine("1. Add account manually");
                Console.WriteLine("2. Add account from otpauth URI");
                Console.WriteLine("3. List accounts");
                Console.WriteLine("4. Generate OTP");
                Console.WriteLine("5. Delete account");
                Console.WriteLine("0. Exit");
                Console.WriteLine();

                Console.Write("Choose option: ");
                string option = Console.ReadLine();

                try
                {
                    if (option == "1")
                        AddAccountManually();
                    else if (option == "2")
                        AddAccountFromOtpAuthUri();
                    else if (option == "3")
                        ListAccounts();
                    else if (option == "4")
                        GenerateOtp();
                    else if (option == "5")
                        DeleteAccount();
                    else if (option == "0")
                        return;
                    else
                        Pause("Invalid option.");
                }
                catch (Exception ex)
                {
                    Pause("Error: " + ex.Message);
                }
            }
        }

        private static void AddAccountManually()
        {
            Console.Clear();
            Console.WriteLine("Add account manually");
            Console.WriteLine("--------------------");
            Console.WriteLine();

            Console.Write("Site name: ");
            string siteName = Console.ReadLine();

            Console.Write("Account name/email optional: ");
            string accountName = Console.ReadLine();

            Console.Write("Base32 secret: ");
            string secret = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(siteName))
                throw new InvalidOperationException("Site name is required.");

            if (string.IsNullOrWhiteSpace(secret))
                throw new InvalidOperationException("Secret is required.");

            // Validate secret by generating a code once.
            TotpGenerator.GenerateTotp(secret);

            OtpAccount account = new OtpAccount
            {
                SiteName = siteName.Trim(),
                Issuer = siteName.Trim(),
                AccountName = accountName ?? string.Empty,
                Secret = secret.Trim(),
                Algorithm = "SHA1",
                Digits = 6,
                Period = 30
            };

            _storage.Add(account);

            Pause("Account saved.");
        }

        private static void AddAccountFromOtpAuthUri()
        {
            Console.Clear();
            Console.WriteLine("Add account from otpauth URI");
            Console.WriteLine("----------------------------");
            Console.WriteLine();

            Console.WriteLine("Paste otpauth URI:");
            string uri = Console.ReadLine();

            OtpAccount account = OtpAuthUriParser.Parse(uri);

            if (string.IsNullOrWhiteSpace(account.SiteName))
            {
                Console.Write("Site name: ");
                account.SiteName = Console.ReadLine();
            }

            if (string.IsNullOrWhiteSpace(account.SiteName))
                throw new InvalidOperationException("Site name is required.");

            // Validate parsed secret.
            TotpGenerator.GenerateTotp(
                account.Secret,
                account.Digits,
                account.Period,
                account.Algorithm);

            _storage.Add(account);

            Pause("Account saved.");
        }

        private static void ListAccounts()
        {
            Console.Clear();
            Console.WriteLine("Saved accounts");
            Console.WriteLine("--------------");
            Console.WriteLine();

            List<OtpAccount> accounts = _storage.Load();

            if (accounts.Count == 0)
            {
                Pause("No accounts saved.");
                return;
            }

            for (int i = 0; i < accounts.Count; i++)
            {
                OtpAccount account = accounts[i];

                Console.WriteLine(
                    "{0}. {1} {2}",
                    i + 1,
                    account.SiteName,
                    string.IsNullOrWhiteSpace(account.AccountName)
                        ? string.Empty
                        : "(" + account.AccountName + ")");
            }

            Pause(null);
        }

        private static void GenerateOtp()
        {
            OtpAccount account = SelectAccount();

            if (account == null)
                return;

            Console.Clear();
            Console.WriteLine("Generate OTP");
            Console.WriteLine("------------");
            Console.WriteLine();
            Console.WriteLine("Site: " + account.SiteName);

            if (!string.IsNullOrWhiteSpace(account.AccountName))
                Console.WriteLine("Account: " + account.AccountName);

            Console.WriteLine();

            string code = TotpGenerator.GenerateTotp(
                account.Secret,
                account.Digits,
                account.Period,
                account.Algorithm);

            Console.WriteLine("Current OTP: " + code);
            Console.WriteLine("Remaining seconds: " + TotpGenerator.GetRemainingSeconds(account.Period));

            Pause(null);
        }

        private static void DeleteAccount()
        {
            OtpAccount account = SelectAccount();

            if (account == null)
                return;

            Console.WriteLine();
            Console.Write("Delete '" + account.SiteName + "'? y/n: ");
            string answer = Console.ReadLine();

            if (!string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase))
            {
                Pause("Delete cancelled.");
                return;
            }

            _storage.Delete(account.Id);

            Pause("Account deleted.");
        }

        private static OtpAccount SelectAccount()
        {
            Console.Clear();
            Console.WriteLine("Select account");
            Console.WriteLine("--------------");
            Console.WriteLine();

            List<OtpAccount> accounts = _storage.Load();

            if (accounts.Count == 0)
            {
                Pause("No accounts saved.");
                return null;
            }

            for (int i = 0; i < accounts.Count; i++)
            {
                OtpAccount account = accounts[i];

                Console.WriteLine(
                    "{0}. {1} {2}",
                    i + 1,
                    account.SiteName,
                    string.IsNullOrWhiteSpace(account.AccountName)
                        ? string.Empty
                        : "(" + account.AccountName + ")");
            }

            Console.WriteLine();
            Console.Write("Choose account number: ");
            string input = Console.ReadLine();

            int selectedIndex;

            if (!int.TryParse(input, out selectedIndex))
            {
                Pause("Invalid number.");
                return null;
            }

            selectedIndex--;

            if (selectedIndex < 0 || selectedIndex >= accounts.Count)
            {
                Pause("Account not found.");
                return null;
            }

            return accounts[selectedIndex];
        }

        private static void Pause(string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                Console.WriteLine();
                Console.WriteLine(message);
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
