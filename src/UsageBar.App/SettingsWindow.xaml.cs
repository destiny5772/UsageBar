using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using UsageBar.App.ViewModels;
using UsageBar.App.Views;
using Windows.Graphics;

namespace UsageBar.App;

public sealed partial class SettingsWindow : Window
{
    private MicaController? _micaController;
    private SystemBackdropConfiguration? _backdropConfiguration;

    public SettingsWindow()
    {
        InitializeComponent();
        SetupMicaBackdrop();
        AppIconManager.ApplyToWindow(this);
        App.Windows.Add(this);
        Closed += (_, _) =>
        {
            App.Windows.Remove(this);
            _micaController?.Dispose();
        };

        App.ApplyTheme();
        AppWindow.Resize(new SizeInt32(520, 620));

        var page = new SettingsPage
        {
            ViewModel = App.Services.GetRequiredService<SettingsViewModel>()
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
