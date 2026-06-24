using OTP.Core;
using System;
using System.Security.Principal;

namespace OTP.ConsoleApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Title = "OTP Demo - .NET Framework 4.8";

            Console.WriteLine("OTP Demo");
            Console.WriteLine("--------");
            Console.WriteLine();

            Console.WriteLine("1. Generate from Base32 secret");
            Console.WriteLine("2. Generate from otpauth URI");
            Console.WriteLine();

            Console.Write("Choose option: ");
            string option = Console.ReadLine();

            try
            {
                if (option == "2")
                {
                    RunOtpAuthUriMode();
                }
                else
                {
                    RunSecretMode();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Error:");
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        private static void RunSecretMode()
        {
            Console.WriteLine();
            Console.Write("Enter Base32 secret: ");
            string secret = Console.ReadLine();

            string code = TotpGenerator.GenerateTotp(secret);

            Console.WriteLine();
            Console.WriteLine("Current OTP: " + code);
            Console.WriteLine("Remaining seconds: " + TotpGenerator.GetRemainingSeconds());
        }

        private static void RunOtpAuthUriMode()
        {
            Console.WriteLine();
            Console.WriteLine("Paste otpauth URI:");
            string uri = Console.ReadLine();

            OtpAccount account = OtpAuthUriParser.Parse(uri);

            string code = TotpGenerator.GenerateTotp(
                account.Secret,
                account.Digits,
                account.Period,
                account.Algorithm);

            Console.WriteLine();
            Console.WriteLine("Issuer: " + account.Issuer);
            Console.WriteLine("Account: " + account.AccountName);
            Console.WriteLine("Algorithm: " + account.Algorithm);
            Console.WriteLine("Digits: " + account.Digits);
            Console.WriteLine("Period: " + account.Period);
            Console.WriteLine();
            Console.WriteLine("Current OTP: " + code);
            Console.WriteLine("Remaining seconds: " + TotpGenerator.GetRemainingSeconds(account.Period));
        }
    }
}
