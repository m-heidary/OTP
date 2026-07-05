using OTP.Maui.Pages;

namespace OTP.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(AddAccountPage), typeof(AddAccountPage));
        Routing.RegisterRoute(nameof(QrScanPage), typeof(QrScanPage));
    }
}
