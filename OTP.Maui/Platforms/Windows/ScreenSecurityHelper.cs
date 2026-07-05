#if WINDOWS
using WinRT.Interop;
using WinUiWindow = Microsoft.UI.Xaml.Window;

namespace OTP.Maui.Platforms.Windows;

public static class ScreenSecurityHelper
{
    private const uint WdaExcludeFromCapture = 0x00000011;

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool SetWindowDisplayAffinity(nint hWnd, uint affinity);

    public static void Enable()
    {
        nint hwnd = GetWindowHandle();
        if (hwnd == nint.Zero)
            return;

        SetWindowDisplayAffinity(hwnd, WdaExcludeFromCapture);
    }

    public static void Disable()
    {
        nint hwnd = GetWindowHandle();
        if (hwnd == nint.Zero)
            return;

        SetWindowDisplayAffinity(hwnd, 0);
    }

    private static nint GetWindowHandle()
    {
        var window = Microsoft.Maui.Controls.Application.Current?.Windows.FirstOrDefault()?.Handler?.PlatformView as WinUiWindow;
        return window is null ? nint.Zero : WindowNative.GetWindowHandle(window);
    }
}
#endif
