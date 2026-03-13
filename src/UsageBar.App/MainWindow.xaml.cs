using System.Drawing;
using System.Runtime.InteropServices;
using CommunityToolkit.Mvvm.Input;
using H.NotifyIcon;
using H.NotifyIcon.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using UsageBar.App.ViewModels;
using UsageBar.App.Views;
using UsageBar.Core.Models;
using Windows.Graphics;

namespace UsageBar.App;

public sealed partial class MainWindow : Window
{
    [StructLayout(LayoutKind.Sequential)]
    private struct NativePoint
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetCursorPos(out NativePoint point);

    private readonly MainViewModel _viewModel;
    private TaskbarIcon? _trayIcon;
    private DesktopAcrylicController? _acrylicController;
    private SystemBackdropConfiguration? _backdropConfiguration;
    private DispatcherTimer? _animationTimer;
    private bool _isWindowVisible;
    private bool _isAnimating;
    private int _startX;
    private int _targetX;
    private int _fixedY;
    private int _animationStep;

    private const int WindowWidth = 336;
    private int _windowHeight = 400;
    private const int AnimationSteps = 10;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = App.Services.GetRequiredService<MainViewModel>();

        SetupAcrylicBackdrop();
        ConfigureWindow();
        AppIconManager.ApplyToWindow(this);

        ContentFrame.KeyDown += OnKeyDown;
        ContentFrame.Navigated += OnFrameNavigated;
        ContentFrame.Navigate(typeof(MainPage));
        ContentFrame.Loaded += OnContentLoaded;
        Activated += OnWindowActivated;
        Closed += OnWindowClosed;
    }

    private void UpdateAppWindowSize()
    {
        if (ContentFrame.Content is not FrameworkElement content)
        {
            return;
        }

        content.Measure(new Windows.Foundation.Size(WindowWidth, double.PositiveInfinity));
        var desiredHeight = (int)Math.Ceiling(content.DesiredSize.Height) + 8;

        var displayArea = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary);
        if (displayArea != null)
        {
            var maxHeight = displayArea.WorkArea.Height - 48;
            if (desiredHeight > maxHeight)
            {
                desiredHeight = maxHeight;
            }
        }

        if (desiredHeight < 200)
        {
            desiredHeight = 200;
        }

        if (desiredHeight != _windowHeight)
        {
            _windowHeight = desiredHeight;
            AppWindow.Resize(new SizeInt32(WindowWidth, _windowHeight));

            if (_isWindowVisible && !_isAnimating)
            {
                var workArea = displayArea?.WorkArea ?? new Windows.Graphics.RectInt32();
                _fixedY = workArea.Y + workArea.Height - _windowHeight - 8;
                AppWindow.Move(new PointInt32(_targetX, _fixedY));
            }
        }
    }

    private void OnContentLoaded(object sender, RoutedEventArgs e)
    {
        ContentFrame.Loaded -= OnContentLoaded;

        _trayIcon = new TaskbarIcon
        {
            ToolTipText = "UsageBar",
            NoLeftClickDelay = true,
            LeftClickCommand = new RelayCommand(ToggleWindow),
            RightClickCommand = new RelayCommand(ShowTrayContextMenuAtCursor),
            MenuActivation = PopupActivationMode.None,
            ContextMenuMode = ContextMenuMode.PopupMenu
        };

        var menu = new MenuFlyout();
        var settings = new MenuFlyoutItem
        {
            Text = "Settings",
            Command = new RelayCommand(OnSettingsRequested)
        };
        menu.Items.Add(settings);

        var diagnostics = new MenuFlyoutItem
        {
            Text = "Diagnostics",
            Command = new RelayCommand(App.Current.ShowSetupWindow)
        };
        menu.Items.Add(diagnostics);
        menu.Items.Add(new MenuFlyoutSeparator());

        var quit = new MenuFlyoutItem
        {
            Text = "Quit",
            Command = new RelayCommand(() => Application.Current.Exit())
        };
        menu.Items.Add(quit);

        _trayIcon.ContextFlyout = menu;
        _trayIcon.UpdateIcon(AppIconManager.GetIcon() ?? SystemIcons.Application);
        _trayIcon.ForceCreate();

        HideWindow();
    }

    private void ShowTrayContextMenuAtCursor()
    {
        if (_trayIcon is null)
        {
            return;
        }

        if (!GetCursorPos(out var point))
        {
            return;
        }

        _trayIcon.ShowContextMenu(new System.Drawing.Point(point.X, point.Y));
    }

    private void OnFrameNavigated(object sender, Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
    {
        if (e.Content is MainPage mainPage)
        {
            mainPage.ProviderDetailRequested += OnProviderDetailRequested;
            mainPage.SettingsRequested += (_, _) => OnSettingsRequested();
            mainPage.CardsRendered += (_, _) => UpdateAppWindowSize();
        }
        else if (e.Content is ProviderDetailPage detailPage)
        {
            detailPage.BackRequested += (_, _) =>
            {
                if (ContentFrame.CanGoBack)
                {
                    ContentFrame.GoBack();
                }
            };
        }

        DispatcherQueue.TryEnqueue(UpdateAppWindowSize);
    }

    private void OnProviderDetailRequested(object? sender, UsageSnapshot snapshot)
    {
        ContentFrame.Navigate(typeof(ProviderDetailPage), snapshot, new SlideNavigationTransitionInfo
        {
            Effect = SlideNavigationTransitionEffect.FromRight
        });
    }

    private void OnSettingsRequested()
    {
        var window = new SettingsWindow();
        window.Activate();
    }

    private void ToggleWindow()
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            if (_isWindowVisible)
            {
                HideWindow();
            }
            else
            {
                ShowWindow();
            }
        });
    }

    private void ShowWindow()
    {
        if (_isAnimating)
        {
            return;
        }

        UpdateAppWindowSize();

        var displayArea = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary);
        if (displayArea is null)
        {
            return;
        }

        var workArea = displayArea.WorkArea;
        _startX = workArea.X + workArea.Width;
        _targetX = workArea.X + workArea.Width - WindowWidth - 8;
        _fixedY = workArea.Y + workArea.Height - _windowHeight - 8;

        AppWindow.Move(new PointInt32(_startX, _fixedY));
        WindowExtensions.Show(this);
        Activate();
        _isWindowVisible = true;
        PlaySlideAnimation(isShowing: true);
    }

    private void HideWindow()
    {
        if (_isAnimating || !_isWindowVisible)
        {
            WindowExtensions.Hide(this);
            _isWindowVisible = false;
            return;
        }

        var displayArea = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary);
        var workAreaRight = displayArea?.WorkArea.X + displayArea?.WorkArea.Width ?? AppWindow.Position.X + WindowWidth;
        _startX = AppWindow.Position.X;
        _targetX = workAreaRight;
        _fixedY = AppWindow.Position.Y;
        PlaySlideAnimation(isShowing: false);
    }

    private void PlaySlideAnimation(bool isShowing)
    {
        _isAnimating = true;
        _animationStep = 0;

        _animationTimer?.Stop();
        _animationTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(isShowing ? 15 : 10)
        };

        _animationTimer.Tick += (_, _) =>
        {
            _animationStep++;
            var progress = Math.Min(1d, (double)_animationStep / AnimationSteps);
            var eased = isShowing ? 1 - Math.Pow(1 - progress, 3) : Math.Pow(progress, 3);
            var currentX = (int)(_startX + ((_targetX - _startX) * eased));
            AppWindow.Move(new PointInt32(currentX, _fixedY));

            if (_animationStep < AnimationSteps)
            {
                return;
            }

            _animationTimer?.Stop();
            _isAnimating = false;
            if (!isShowing)
            {
                WindowExtensions.Hide(this);
                _isWindowVisible = false;
            }
        };

        _animationTimer.Start();
    }

    private void ConfigureWindow()
    {
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsAlwaysOnTop = true;
            presenter.IsResizable = false;
            presenter.IsMaximizable = false;
            presenter.IsMinimizable = false;
            presenter.SetBorderAndTitleBar(true, false);
        }

        AppWindow.IsShownInSwitchers = false;
        AppWindow.Resize(new SizeInt32(WindowWidth, _windowHeight));
    }

    private void SetupAcrylicBackdrop()
    {
        if (!DesktopAcrylicController.IsSupported())
        {
            return;
        }

        _acrylicController = new DesktopAcrylicController();
        _backdropConfiguration = new SystemBackdropConfiguration
        {
            IsInputActive = true,
            Theme = SystemBackdropTheme.Default
        };

        _acrylicController.SetSystemBackdropConfiguration(_backdropConfiguration);
        _acrylicController.AddSystemBackdropTarget(
            WinRT.CastExtensions.As<Microsoft.UI.Composition.ICompositionSupportsSystemBackdrop>(this));
    }

    private void OnWindowActivated(object sender, WindowActivatedEventArgs args)
    {
        if (_backdropConfiguration is not null)
        {
            _backdropConfiguration.IsInputActive = args.WindowActivationState != WindowActivationState.Deactivated;
        }

        if (args.WindowActivationState == WindowActivationState.Deactivated && _isWindowVisible && !_isAnimating)
        {
            HideWindow();
        }
    }

    private void OnWindowClosed(object sender, WindowEventArgs args)
    {
        _animationTimer?.Stop();
        _trayIcon?.Dispose();
        AppIconManager.Dispose();
        _acrylicController?.Dispose();
    }

    private void OnKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != Windows.System.VirtualKey.Escape)
        {
            return;
        }

        if (ContentFrame.CanGoBack)
        {
            ContentFrame.GoBack();
            return;
        }

        HideWindow();
    }
}
