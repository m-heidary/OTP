using System;
using System.IO;
using System.Linq;
using System.Text;
using Spectre.Console;
using OTP.Core.Services;

namespace OTP.ConsoleApp
{
    // تغییر نام فضای نام به OTP.ConsoleApp برای جلوگیری از تداخل با کلمه کلیدی Console
    internal class Program
    {
        private static OtpAccountStorage _storage;
        private static ConsoleMenu _menu;
        private static string _selectedVaultPath;
        private static string _selectedVaultName;

        static void Main(string[] args)
        {
            ConfigureConsole();

            try
            {
                _selectedVaultPath = SelectVaultPath();
                _selectedVaultName = Path.GetFileNameWithoutExtension(_selectedVaultPath);

                _storage = new OtpAccountStorage(_selectedVaultPath);

                // مقداردهی منو - فرض بر این است که سازنده OtpAccountStorage می‌گیرد
                _menu = new ConsoleMenu(_storage);

                if (!_storage.VaultExists)
                {
                    SetupNewVault();
                }
                else
                {
                    UnlockVault();
                }

                RunMenu();
            }
            catch (Exception ex)
            {
                AnsiConsole.WriteException(ex, ExceptionFormats.ShortenPaths | ExceptionFormats.ShortenTypes);
                AnsiConsole.MarkupLine("[red]Application terminated due to an unexpected error.[/]");
                System.Console.WriteLine("Press any key to exit...");
                System.Console.ReadKey();
            }
        }

        private static void ConfigureConsole()
        {
            try
            {
                System.Console.InputEncoding = Encoding.UTF8;
                System.Console.OutputEncoding = Encoding.UTF8;
                System.Console.Title = "OTP Professional Console";
            }
            catch
            {
                // در برخی محیط‌های ترمینال قدیمی ممکن است تغییر انکودینگ خطا بدهد
            }

            AnsiConsole.Profile.Capabilities.Unicode = SupportsUnicode();
        }

        private static bool SupportsUnicode()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WT_SESSION")))
                    return true;

                string term = Environment.GetEnvironmentVariable("TERM");
                if (!string.IsNullOrWhiteSpace(term) && term != "dumb")
                    return true;

                if (System.Console.OutputEncoding != null && System.Console.OutputEncoding.CodePage == 65001)
                    return true;
            }
            catch
            {
            }

            return false;
        }

        private static string SelectVaultPath()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string vaultDirectory = Path.Combine(appData, "OTPVault", "Vaults");

            if (!Directory.Exists(vaultDirectory))
                Directory.CreateDirectory(vaultDirectory);

            string[] vaultFiles = Directory.GetFiles(vaultDirectory, "*.json")
                                           .OrderBy(f => f)
                                           .ToArray();

            // اگر هیچ فایلی نبود، مستقیم برو برای ساخت اولین والت
            if (vaultFiles.Length == 0)
            {
                return CreateVaultPath(vaultDirectory);
            }

            var choices = vaultFiles
                .Select(f => Path.GetFileNameWithoutExtension(f))
                .ToList();

            choices.Add("[blue]+ Create new vault[/]");

            string selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select a [green]Vault[/] to open:")
                    .PageSize(10)
                    .AddChoices(choices));

            if (selected == "[blue]+ Create new vault[/]")
            {
                return CreateVaultPath(vaultDirectory);
            }

            return Path.Combine(vaultDirectory, selected + ".json");
        }

        private static string CreateVaultPath(string vaultDirectory)
        {
            while (true)
            {
                string vaultName = AnsiConsole.Ask<string>("Enter a name for the new [green]Vault[/] (e.g. Personal, Work):").Trim();

                if (string.IsNullOrWhiteSpace(vaultName))
                {
                    AnsiConsole.MarkupLine("[red]Vault name cannot be empty.[/]");
                    continue;
                }

                // پاکسازی نام فایل از کاراکترهای غیرمجاز
                foreach (char c in Path.GetInvalidFileNameChars())
                {
                    vaultName = vaultName.Replace(c, '_');
                }

                string fullPath = Path.Combine(vaultDirectory, vaultName + ".json");

                if (File.Exists(fullPath))
                {
                    AnsiConsole.MarkupLine("[yellow]A vault with this name already exists.[/]");
                    continue;
                }

                return fullPath;
            }
        }

        private static void SetupNewVault()
        {
            AnsiConsole.Write(new Rule($"[yellow]Setup New Vault:[/] [aqua]{EscapeMarkup(_selectedVaultName)}[/]").RuleStyle("grey"));

            string password;
            while (true)
            {
                password = AnsiConsole.Prompt(
                    new TextPrompt<string>("Set a [green]Master Password[/]:")
                        .PromptStyle("red")
                        .Secret());

                var confirm = AnsiConsole.Prompt(
                    new TextPrompt<string>("Confirm [green]Master Password[/]:")
                        .PromptStyle("red")
                        .Secret());

                if (password == confirm && !string.IsNullOrEmpty(password))
                    break;

                AnsiConsole.MarkupLine("[red]Passwords do not match or are empty. Try again.[/]");
            }

            string recoveryKey = "";
            AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .Start("Generating secure vault...", ctx =>
                {
                    recoveryKey = _storage.CreateNewVault(password);
                });

            AnsiConsole.WriteLine();
            AnsiConsole.Write(
                new Panel(new Text(recoveryKey, new Style(Color.Yellow, Color.Black)))
                    .Header("[bold] YOUR RECOVERY KEY [/]")
                    .Border(BoxBorder.Double)
                    .Padding(1, 1, 1, 1));

            AnsiConsole.MarkupLine("[bold red]WARNING:[/] This key is the ONLY way to recover your accounts if you forget your password.");

            if (AnsiConsole.Confirm("Save Recovery Key to Desktop?", true))
            {
                SaveRecoveryKeyToFile(recoveryKey);
            }

            AnsiConsole.MarkupLine("[green]Vault setup completed successfully.[/]");
            AnsiConsole.MarkupLine("Press [grey]Enter[/] to continue...");
            System.Console.ReadLine();
        }

        private static void SaveRecoveryKeyToFile(string recoveryKey)
        {
            try
            {
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string fileName = $"Recovery_Key_{_selectedVaultName}_{DateTime.Now:yyyyMMdd}.txt";
                string path = Path.Combine(desktop, fileName);

                string content = $"Vault: {_selectedVaultName}\nCreated: {DateTime.Now}\nRecovery Key: {recoveryKey}\n\nKeep this offline and secure.";
                File.WriteAllText(path, content);

                AnsiConsole.MarkupLine($"[green]File saved to:[/] [blue]{EscapeMarkup(path)}[/]");
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Could not save file:[/] {EscapeMarkup(ex.Message)}");
            }
        }

        private static void UnlockVault()
        {
            AnsiConsole.Write(new Rule($"[yellow]Unlock:[/] [aqua]{EscapeMarkup(_selectedVaultName)}[/]").RuleStyle("grey"));

            int attempts = 0;
            while (attempts < 5)
            {
                string password = AnsiConsole.Prompt(
                    new TextPrompt<string>($"Enter [green]Master Password[/] (Attempt {attempts + 1}/5):")
                        .PromptStyle("red")
                        .Secret());

                if (_storage.Unlock(password))
                {
                    AnsiConsole.MarkupLine("[green]Access Granted.[/]");
                    return;
                }

                attempts++;
                AnsiConsole.MarkupLine("[red]Invalid Password.[/]");
            }

            AnsiConsole.MarkupLine("[bold red]Account locked due to too many attempts.[/]");
            if (AnsiConsole.Confirm("Use Recovery Key instead?", true))
            {
                string rKey = AnsiConsole.Ask<string>("Enter [yellow]Recovery Key[/]:");
                if (_storage.UnlockByRecoveryKey(rKey))
                {
                    AnsiConsole.MarkupLine("[green]Recovery Successful. Access Granted.[/]");
                    return;
                }
                AnsiConsole.MarkupLine("[red]Invalid Recovery Key. Application closing.[/]");
            }

            Environment.Exit(0);
        }

        private static void RunMenu()
        {
            // این متد سعی می کند یکی از متدهای رایج برای شروع منو را در کلاس ConsoleMenu پیدا و اجرا کند
            var method = _menu.GetType().GetMethod("Run")
                         ?? _menu.GetType().GetMethod("Show")
                         ?? _menu.GetType().GetMethod("ShowMainMenu");

            if (method != null)
            {
                method.Invoke(_menu, null);
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Error: Could not find Run() or Show() method in ConsoleMenu class.[/]");
            }
        }

        private static string EscapeMarkup(string text)
        {
            return Markup.Escape(text ?? string.Empty);
        }
    }
}
