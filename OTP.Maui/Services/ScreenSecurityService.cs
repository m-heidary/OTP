namespace OTP.Maui.Services;

public sealed class ScreenSecurityService : IScreenSecurityService
{
    public void EnableSecureDisplay()
    {
#if ANDROID
        Platforms.Android.ScreenSecurityHelper.Enable();
#elif WINDOWS
        Platforms.Windows.ScreenSecurityHelper.Enable();
#endif
    }

    public void DisableSecureDisplay()
    {
#if ANDROID
        Platforms.Android.ScreenSecurityHelper.Disable();
#elif WINDOWS
        Platforms.Windows.ScreenSecurityHelper.Disable();
#endif
    }
}
