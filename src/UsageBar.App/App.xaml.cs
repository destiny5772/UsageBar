using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using UsageBar.App.ViewModels;
using UsageBar.Core.Abstractions;
using UsageBar.Infrastructure.Cache;
using UsageBar.Infrastructure.Process;
using UsageBar.Infrastructure.Settings;
using UsageBar.Infrastructure.Startup;
using UsageBar.Providers.Adapters;
using UsageBar.Providers.Codex;

namespace UsageBar.App;

public partial class App : Application
{
    private static Mutex? _mutex;
    private const string MutexName = "UsageBar_SingleInstance";

    private MainWindow? _mainWindow;
    private SetupWindow? _setupWindow;

    public static IServiceProvider Services { get; private set; } = null!;

    public static List<Window> Windows { get; } = [];

    public static new App Current => (App)Application.Current;

    public App()
    {
        InitializeComponent();
        Services = ConfigureServices();
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        _mutex = new Mutex(true, MutexName, out var createdNew);
        if (!createdNew)
        {
            Exit();
            return;
        }

        var settings = Services.GetRequiredService<ISettingsService>();
        var cache = Services.GetRequiredService<ICacheService>();

        await settings.LoadAsync();
        await cache.LoadAsync();

        StartMainWindow();

        var mainViewModel = Services.GetRequiredService<MainViewModel>();
        await mainViewModel.InitializeAsync();

        var diagnostics = await Services.GetRequiredService<StartupDiagnosticsService>().CheckAsync();
        await Services.GetRequiredService<SetupViewModel>().LoadAsync(diagnostics);

        if (settings.Settings.LaunchDiagnosticsWhenUnavailable && !diagnostics.AnyAvailable)
        {
            ShowSetupWindow();
        }

        await mainViewModel.StartAsync();
    }

    public static void ApplyTheme()
    {
        var settingsService = Services.GetRequiredService<ISettingsService>();
        var theme = settingsService.Settings.Theme switch
        {
            AppThemePreference.Light => ElementTheme.Light,
            AppThemePreference.Dark => ElementTheme.Dark,
            _ => ElementTheme.Default
        };

        foreach (var window in Windows)
        {
            if (window.Content is FrameworkElement rootElement)
            {
                rootElement.RequestedTheme = theme;
            }
        }
    }

    private void StartMainWindow()
    {
        _mainWindow = new MainWindow();
        Windows.Add(_mainWindow);
        _mainWindow.Closed += (_, _) =>
        {
            Windows.Remove(_mainWindow);
            ReleaseMutex();
        };
        _mainWindow.Activate();
        ApplyTheme();
    }

    public void ShowSetupWindow()
    {
        if (_setupWindow is not null)
        {
            _setupWindow.Activate();
            return;
        }

        _setupWindow = new SetupWindow();
        Windows.Add(_setupWindow);
        _setupWindow.Closed += (_, _) =>
        {
            Windows.Remove(_setupWindow);
            _setupWindow = null;
        };
        _setupWindow.Activate();
        ApplyTheme();
    }

    private static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddLogging(builder =>
        {
#if DEBUG
            builder.AddDebug();
            builder.SetMinimumLevel(LogLevel.Debug);
#else
            builder.SetMinimumLevel(LogLevel.Information);
#endif
        });

        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<ICacheService, CacheService>();
        services.AddSingleton<IProcessRunner, ProcessRunner>();

        services.AddSingleton<CodexProvider>();
        services.AddSingleton<IUsageProvider>(sp => sp.GetRequiredService<CodexProvider>());
        services.AddSingleton<IProviderDiagnostics>(sp => sp.GetRequiredService<CodexProvider>());

        services.AddSingleton<NodeAdapterHost>();

        services.AddSingleton<ClaudeZhipuProvider>();
        services.AddSingleton<IUsageProvider>(sp => sp.GetRequiredService<ClaudeZhipuProvider>());
        services.AddSingleton<IProviderDiagnostics>(sp => sp.GetRequiredService<ClaudeZhipuProvider>());

        services.AddSingleton<GeminiProvider>();
        services.AddSingleton<IUsageProvider>(sp => sp.GetRequiredService<GeminiProvider>());
        services.AddSingleton<IProviderDiagnostics>(sp => sp.GetRequiredService<GeminiProvider>());

        services.AddSingleton<StartupDiagnosticsService>();

        services.AddSingleton<MainViewModel>();
        services.AddTransient<ProviderDetailViewModel>();
        services.AddSingleton<SetupViewModel>();
        services.AddSingleton<SettingsViewModel>();

        return services.BuildServiceProvider();
    }

    private static void ReleaseMutex()
    {
        if (_mutex is null)
        {
            return;
        }

        try
        {
            _mutex.ReleaseMutex();
        }
        catch (ApplicationException)
        {
        }

        _mutex.Dispose();
        _mutex = null;
    }
}
