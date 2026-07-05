using OTP.Maui.Services;
using OTP.Maui.ViewModels;

namespace OTP.Maui.Pages;

public partial class AddAccountPage : ContentPage, IQueryAttributable
{
    private readonly AddAccountViewModel _viewModel;
    private readonly IScreenSecurityService _screenSecurity;
    private string? _pendingUri;

    public AddAccountPage(AddAccountViewModel viewModel, IScreenSecurityService screenSecurity)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _screenSecurity = screenSecurity;
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("otpauth", out object? value) && value is string uri)
            _pendingUri = uri;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _screenSecurity.EnableSecureDisplay();

        if (!string.IsNullOrWhiteSpace(_pendingUri))
        {
            _viewModel.ApplyScannedUri(_pendingUri);
            _pendingUri = null;
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _screenSecurity.DisableSecureDisplay();
        _viewModel.ClearSensitiveData();
    }
}
