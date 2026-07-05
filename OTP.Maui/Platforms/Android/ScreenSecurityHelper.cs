#if ANDROID
using Android.Views;

namespace OTP.Maui.Platforms.Android;

public static class ScreenSecurityHelper
{
    public static void Enable()
    {
        var window = Platform.CurrentActivity?.Window;
        if (window is null)
            return;

        window.SetFlags(WindowManagerFlags.Secure, WindowManagerFlags.Secure);
    }

    public static void Disable()
    {
        var window = Platform.CurrentActivity?.Window;
        if (window is null)
            return;

        window.ClearFlags(WindowManagerFlags.Secure);
    }
}
#endif
