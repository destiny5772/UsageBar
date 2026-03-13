using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Controls;

namespace UsageBar.App.Controls;

/// <summary>
/// A Button styled as plain text with a hand cursor on hover.
/// Inheriting Button is required to access the protected ProtectedCursor API.
/// </summary>
public sealed class ClickableTextButton : Button
{
    public ClickableTextButton()
    {
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Hand);
    }
}
