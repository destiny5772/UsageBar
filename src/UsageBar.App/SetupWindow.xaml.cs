using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using UsageBar.App.ViewModels;
using UsageBar.App.Views;
using Windows.Graphics;

namespace UsageBar.App;

public sealed partial class SetupWindow : Window
{
    private MicaController? _micaController;
    private SystemBackdropConfiguration? _backdropConfiguration;

    public SetupWindow()
    {
        InitializeComponent();
        SetupMicaBackdrop();
        AppIconManager.ApplyToWindow(this);
        App.ApplyTheme();
        AppWindow.Resize(new SizeInt32(520, 560));

        var page = new SetupPage
        {
            ViewModel = App.Services.GetRequiredService<SetupViewModel>()
        };
        ContentFrame.Content = page;
    }

    private void SetupMicaBackdrop()
    {
        if (!MicaController.IsSupported())
        {
            return;
        }

        _micaController = new MicaController { Kind = MicaKind.Base };
        _backdropConfiguration = new SystemBackdropConfiguration
        {
            IsInputActive = true,
            Theme = SystemBackdropTheme.Default
        };
        _micaController.SetSystemBackdropConfiguration(_backdropConfiguration);
        _micaController.AddSystemBackdropTarget(
            WinRT.CastExtensions.As<Microsoft.UI.Composition.ICompositionSupportsSystemBackdrop>(this));
    }
}
