using System.Drawing;
using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace UsageBar.App;

internal static class AppIconManager
{
    private const uint WmSetIcon = 0x0080;
    private static readonly nint IconSmall = 0;
    private static readonly nint IconBig = 1;
    private static Icon? _icon;

    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint hWnd, uint msg, nint wParam, nint lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(nint hIcon);

    public static Icon? GetIcon()
    {
        if (_icon is not null)
        {
            return _icon;
        }

        var iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcon.png");
        if (!File.Exists(iconPath))
        {
            return null;
        }

        using var bitmap = new Bitmap(iconPath);
        var hIcon = bitmap.GetHicon();

        try
        {
            using var icon = Icon.FromHandle(hIcon);
            _icon = (Icon)icon.Clone();
            return _icon;
        }
        finally
        {
            _ = DestroyIcon(hIcon);
        }
    }

    public static void ApplyToWindow(Window window)
    {
        var icon = GetIcon();
        if (icon is null)
        {
            return;
        }

        var handle = WindowNative.GetWindowHandle(window);
        _ = SendMessage(handle, WmSetIcon, IconSmall, icon.Handle);
        _ = SendMessage(handle, WmSetIcon, IconBig, icon.Handle);
    }

    public static void Dispose()
    {
        _icon?.Dispose();
        _icon = null;
    }
}
