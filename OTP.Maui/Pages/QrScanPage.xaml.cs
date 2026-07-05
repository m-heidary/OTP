using ZXing.Net.Maui;

namespace OTP.Maui.Pages;

public partial class QrScanPage : ContentPage
{
    private bool _handled;

    public QrScanPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _handled = false;

        var status = await Permissions.RequestAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            StatusLabel.Text = "دسترسی به دوربین داده نشد.";
            Scanner.IsDetecting = false;
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        Scanner.IsDetecting = false;
    }

    private async void OnBarcodesDetected(object? sender, BarcodeDetectionEventArgs e)
    {
        if (_handled || e.Results.Length == 0)
            return;

        string? value = e.Results[0].Value;
        if (string.IsNullOrWhiteSpace(value) ||
            !value.StartsWith("otpauth://", StringComparison.OrdinalIgnoreCase))
            return;

        _handled = true;
        Scanner.IsDetecting = false;

        string encoded = Uri.EscapeDataString(value.Trim());
        await Shell.Current.GoToAsync($"..?otpauth={encoded}");
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
