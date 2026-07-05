using Microsoft.Extensions.Logging;
using OTP.Maui.Pages;
using OTP.Maui.Services;
using OTP.Maui.ViewModels;
using ZXing.Net.Maui.Controls;

namespace OTP.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseBarcodeReader()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<AppSessionService>();
        builder.Services.AddSingleton<SecureClipboardService>();
        builder.Services.AddSingleton<IScreenSecurityService, ScreenSecurityService>();
        builder.Services.AddSingleton<IBiometricVaultService, BiometricVaultService>();

        builder.Services.AddTransient<VaultListViewModel>();
        builder.Services.AddTransient<UnlockViewModel>();
        builder.Services.AddTransient<SetupViewModel>();
        builder.Services.AddTransient<AccountsViewModel>();
        builder.Services.AddTransient<AddAccountViewModel>();

        builder.Services.AddTransient<VaultListPage>();
        builder.Services.AddTransient<UnlockPage>();
        builder.Services.AddTransient<SetupPage>();
        builder.Services.AddTransient<AccountsPage>();
        builder.Services.AddTransient<AddAccountPage>();
        builder.Services.AddTransient<QrScanPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
