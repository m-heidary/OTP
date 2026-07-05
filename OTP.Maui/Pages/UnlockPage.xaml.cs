using OTP.Maui.Services;
using OTP.Maui.ViewModels;

namespace OTP.Maui.Pages;

public partial class UnlockPage : ContentPage
{
    private readonly UnlockViewModel _viewModel;
    private readonly IScreenSecurityService _screenSecurity;

    public UnlockPage(UnlockViewModel viewModel, IScreenSecurityService screenSecurity)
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
