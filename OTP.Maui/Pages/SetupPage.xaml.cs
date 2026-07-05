using OTP.Maui.Services;
using OTP.Maui.ViewModels;

namespace OTP.Maui.Pages;

public partial class SetupPage : ContentPage
{
    private readonly SetupViewModel _viewModel;
    private readonly IScreenSecurityService _screenSecurity;

    public SetupPage(SetupViewModel viewModel, IScreenSecurityService screenSecurity)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _screenSecurity = screenSecurity;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.OnAppearing();
        _screenSecurity.EnableSecureDisplay();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _screenSecurity.DisableSecureDisplay();
        _viewModel.ClearSensitiveData();
    }
}
