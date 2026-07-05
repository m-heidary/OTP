using OTP.Maui.Services;

namespace OTP.Maui;

public partial class App : Application
{
    private readonly AppSessionService _session;

    public App(AppSessionService session)
    {
        InitializeComponent();
        _session = session;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override void OnSleep()
    {
        base.OnSleep();
        if (_session.IsUnlocked)
            _session.Lock();
    }

    protected override async void OnResume()
    {
        base.OnResume();
        if (!_session.IsUnlocked && Shell.Current != null)
        {
            await Shell.Current.GoToAsync("//VaultListPage");
        }
    }
}
