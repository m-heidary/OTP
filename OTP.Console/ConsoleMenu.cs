using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using OTP.Core.Models;
using OTP.Core.Services;
using Spectre.Console;

namespace OTP.ConsoleApp
{
    public class ConsoleMenu
    {
        private readonly OtpAccountStorage _storage;
        private int _selectedIndex = 0;

        public ConsoleMenu(OtpAccountStorage storage)
        {
            _storage = storage;
        }

        public void Run()
        {
            while (true)
            {
                AnsiConsole.Clear();
                AnsiConsole.Write(
                    new FigletText("OTP VAULT")
                        .LeftJustified()
                        .Color(Color.Cyan1));

                AnsiConsole.Write(new Rule("[grey]Professional Authenticator[/]"));
                AnsiConsole.WriteLine();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Main Menu:")
                        .HighlightStyle(new Style(foreground: Color.Cyan1))
                        .AddChoices(new[]
                        {
                            "View Live OTPs",
                            "Search & Copy OTP",
                            "Add New Account",
                            "Delete Account",
                            "Logout & Exit"
                        }));

                if (choice == "Logout & Exit")
                    break;

                switch (choice)
                {
                    case "View Live OTPs":
                        ShowLive();
                        break;
                    case "Search & Copy OTP":
                        SearchAndCopy();
                        break;
                    case "Add New Account":
                        Add();
                        break;
                    case "Delete Account":
                        Delete();
                        break;
                }
            }
        }

        private void ShowLive()
        {
            var accounts = _storage.GetAccounts().ToList();
            if (!accounts.Any())
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine("[yellow]No accounts found. Please add an account first.[/]");
                Thread.Sleep(1500);
                return;
            }

            if (_selectedIndex >= accounts.Count)
                _selectedIndex = 0;

            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold cyan]LIVE OTP MONITOR[/]");
            AnsiConsole.MarkupLine("[grey]↑/↓: Select | Enter: Open Selected | Esc: Back[/]");
            AnsiConsole.WriteLine();

            bool running = true;
            string lastCopied = string.Empty;

            AnsiConsole.Live(CreateVaultTable(accounts, _selectedIndex, lastCopied))
                .AutoClear(false)
                .Overflow(VerticalOverflow.Ellipsis)
                .Start(ctx =>
                {
                    while (running)
                    {
                        if (Console.KeyAvailable)
                        {
                            var key = Console.ReadKey(true).Key;
                            switch (key)
                            {
                                case ConsoleKey.Escape:
                                    running = false;
                                    break;

                                case ConsoleKey.UpArrow:
                                    _selectedIndex = _selectedIndex > 0 ? _selectedIndex - 1 : accounts.Count - 1;
                                    break;

                                case ConsoleKey.DownArrow:
                                    _selectedIndex = _selectedIndex < accounts.Count - 1 ? _selectedIndex + 1 : 0;
                                    break;

                                case ConsoleKey.Enter:
                                    var selected = accounts[_selectedIndex];
                                    ShowLiveOtpForAccount(selected);
                                    break;
                            }
                        }

                        ctx.UpdateTarget(CreateVaultTable(accounts, _selectedIndex, lastCopied));
                        Thread.Sleep(200);
                    }
                });
        }

        private void ShowLiveOtpForAccount(OTPAccount account)
        {
            if (account == null)
                return;

            bool running = true;
            string copiedMessage = string.Empty;

            AnsiConsole.Live(new Panel(""))
                .AutoClear(true)
                .Overflow(VerticalOverflow.Ellipsis)
                .Start(ctx =>
                {
                    while (running)
                    {
                        int remaining;
                        string code = TotpGenerator.GenerateTotp(
                            account.Secret,
                            out remaining,
                            account.Digits,
                            account.Period,
                            account.Algorithm);

                        string color = remaining < 6 ? "red" : (remaining < 15 ? "yellow" : "green");
                        string bar = new string('━', Math.Max(1, remaining / 3));

                        var panel = new Panel(
                            $"[bold]Account:[/] {Markup.Escape(account.GetDisplayName())}\n" +
                            $"[bold]User:[/] {Markup.Escape(account.AccountName)}\n\n" +
                            $"[bold]OTP Code:[/] [bold {color}]{FormatOtpCode(code)}[/]\n" +
                            $"[bold]Remaining:[/] [{color}]{remaining}s {bar}[/]\n\n" +
                            $"[grey]Enter: Copy OTP | Esc: Back[/]\n" +
                            $"{copiedMessage}")
                        {
                            Header = new PanelHeader("[cyan]Live OTP[/]"),
                            Border = BoxBorder.Rounded,
                            Padding = new Padding(1, 1, 1, 1)
                        };

                        ctx.UpdateTarget(panel);

                        if (Console.KeyAvailable)
                        {
                            var key = Console.ReadKey(true).Key;

                            if (key == ConsoleKey.Escape)
                            {
                                running = false;
                                continue;
                            }

                            if (key == ConsoleKey.Enter)
                            {
                                ClipboardHelper.SetText(code);
                                copiedMessage = $"[green]OTP copied to clipboard at {DateTime.Now:HH:mm:ss}[/]";
                            }
                        }

                        Thread.Sleep(1000);
                    }
                });
        }

        private void SearchAndCopy()
        {
            while (true)
            {
                AnsiConsole.Clear();
                AnsiConsole.Write(new Rule("[yellow]Search & Copy OTP[/]"));

                var accounts = _storage.GetAccounts().ToList();
                if (!accounts.Any())
                {
                    AnsiConsole.MarkupLine("[yellow]No accounts found in vault.[/]");
                    Thread.Sleep(1500);
                    return;
                }

                string query = AnsiConsole.Ask<string>("Search by issuer, account, or site ([grey]leave empty to show all[/]):")
                    ?.Trim();

                var filtered = accounts
                    .Where(a =>
                        string.IsNullOrWhiteSpace(query) ||
                        (!string.IsNullOrWhiteSpace(a.SiteName) && a.SiteName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrWhiteSpace(a.Issuer) && a.Issuer.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrWhiteSpace(a.AccountName) && a.AccountName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0))
                    .OrderBy(a => a.GetDisplayName())
                    .ThenBy(a => a.AccountName)
                    .ToList();

                if (!filtered.Any())
                {
                    AnsiConsole.MarkupLine("[red]No matching accounts found.[/]");
                    if (!AnsiConsole.Confirm("Search again?"))
                        return;

                    continue;
                }

                var choices = new List<string>();
                foreach (var account in filtered)
                {
                    choices.Add(account.Id.ToString() + "||" + account.GetDisplayName() + "||" + (account.AccountName ?? ""));
                }

                choices.Add("__BACK__||Back to menu||");

                var selectedRaw = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[cyan]Select an account[/]")
                        .PageSize(15)
                        .UseConverter(item =>
                        {
                            var parts = item.Split(new[] { "||" }, StringSplitOptions.None);
                            if (parts[0] == "__BACK__")
                                return "[grey]Back to menu[/]";

                            string name = parts.Length > 1 ? parts[1] : "";
                            string accountName = parts.Length > 2 ? parts[2] : "";
                            return $"[white]{name}[/] [grey]{accountName}[/]";
                        })
                        .AddChoices(choices));

                if (selectedRaw.StartsWith("__BACK__"))
                    return;

                string selectedIdStr = selectedRaw.Split(new[] { "||" }, StringSplitOptions.None)[0];
                var selectedAccount = filtered.FirstOrDefault(a => a.Id.ToString() == selectedIdStr);

                if (selectedAccount == null)
                    return;

                ShowLiveOtpForAccount(selectedAccount);
            }
        }

        private Table CreateVaultTable(List<OTPAccount> accounts, int selectedIndex, string lastCopied)
        {
            var table = new Table()
                .Expand()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Grey);

            table.AddColumn(new TableColumn("").Width(2));
            table.AddColumn(new TableColumn("[bold]Account[/]"));
            table.AddColumn(new TableColumn("[bold]OTP Code[/]").Centered());
            table.AddColumn(new TableColumn("[bold]Remaining[/]").Centered());

            for (int i = 0; i < accounts.Count; i++)
            {
                var acc = accounts[i];

                int remaining;
                string code = TotpGenerator.GenerateTotp(
                    acc.Secret,
                    out remaining,
                    acc.Digits,
                    acc.Period,
                    acc.Algorithm);

                bool isSelected = i == selectedIndex;
                string selector = isSelected ? "[cyan]>[/]" : " ";
                string rowStyle = isSelected ? "cyan" : "white";
                string color = remaining < 6 ? "red" : (remaining < 15 ? "yellow" : "green");
                string bar = new string('━', Math.Max(1, remaining / 3));

                string codeDisplay = isSelected
                    ? $"[bold black on {color}]{FormatOtpCode(code)}[/]"
                    : $"[bold {color}]{FormatOtpCode(code)}[/]";

                table.AddRow(
                    selector,
                    $"[{rowStyle}]{Markup.Escape(acc.GetDisplayName())}[/]\n[grey]{Markup.Escape(acc.AccountName)}[/]",
                    codeDisplay,
                    $"[{color}]{remaining}s {bar}[/]");
            }

            if (!string.IsNullOrWhiteSpace(lastCopied))
            {
                table.Caption($"[green]Last Copied:[/] {lastCopied}");
            }

            return table;
        }

        private string FormatOtpCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return string.Empty;

            if (code.Length == 6)
                return code.Insert(3, " ");

            if (code.Length == 8)
                return code.Insert(4, " ");

            return code;
        }

        private void Add()
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[yellow]Add New Account[/]"));

            var site = AnsiConsole.Ask<string>("Issuer / Site (e.g. Google):");
            var email = AnsiConsole.Ask<string>("Account Email / Username:");
            var secret = AnsiConsole.Prompt(
                new TextPrompt<string>("Secret Key:")
                    .PromptStyle("red")
                    .Secret());

            var algorithm = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Algorithm:")
                    .AddChoices("SHA1", "SHA256", "SHA512"));

            var digits = AnsiConsole.Prompt(
                new SelectionPrompt<int>()
                    .Title("Digits:")
                    .AddChoices(6, 8));

            int period = AnsiConsole.Ask<int>("Period in seconds:", 30);

            try
            {
                var account = new OTPAccount
                {
                    Id = Guid.NewGuid(),
                    SiteName = site,
                    Issuer = site,
                    AccountName = email,
                    Secret = (secret ?? string.Empty).Replace(" ", "").ToUpperInvariant(),
                    Algorithm = algorithm,
                    Digits = digits,
                    Period = period
                };

                _storage.AddAccount(account);
                AnsiConsole.MarkupLine("[green]✔ Account saved successfully.[/]");
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]✘ Error:[/] {Markup.Escape(ex.Message)}");
            }

            AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
            Console.ReadKey(true);
        }

        private void Delete()
        {
            AnsiConsole.Clear();
            var accounts = _storage.GetAccounts().ToList();

            if (!accounts.Any())
            {
                AnsiConsole.MarkupLine("[yellow]No accounts to delete.[/]");
                Thread.Sleep(1200);
                return;
            }

            var toDelete = AnsiConsole.Prompt(
                new SelectionPrompt<OTPAccount>()
                    .Title("Select account to [red]DELETE[/]:")
                    .PageSize(15)
                    .UseConverter(a => $"{a.GetDisplayName()}  [grey]{a.AccountName}[/]")
                    .AddChoices(accounts.OrderBy(a => a.GetDisplayName()).ThenBy(a => a.AccountName)));

            if (AnsiConsole.Confirm($"Are you sure you want to delete [red]{Markup.Escape(toDelete.GetDisplayName())}[/]?"))
            {
                _storage.DeleteAccount(toDelete.Id);
                AnsiConsole.MarkupLine("[green]✔ Account deleted.[/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[grey]Delete cancelled.[/]");
            }

            Thread.Sleep(1000);
        }
    }
}
