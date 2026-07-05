using OTP.Maui.ViewModels;

namespace OTP.Maui.Pages;

public partial class VaultListPage : ContentPage
{
    private readonly VaultListViewModel _viewModel;

    public VaultListPage(VaultListViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadVaults();
        VaultsView.SelectedItem = null;
    }

    private async void OnVaultSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not string vaultName)
            return;

        VaultsView.SelectedItem = null;
        if (_viewModel.SelectVaultCommand.CanExecute(vaultName))
            await _viewModel.SelectVaultCommand.ExecuteAsync(vaultName);
    }
}
