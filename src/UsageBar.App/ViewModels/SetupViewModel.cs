using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using UsageBar.Infrastructure.Startup;

namespace UsageBar.App.ViewModels;

public partial class SetupViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<string> _diagnosticLines = [];

    public Task LoadAsync(StartupDiagnosticsReport report)
    {
        DiagnosticLines = new ObservableCollection<string>(
            report.ProviderDiagnostics.Select(item => $"{item.Severity}: {item.Message}"));
        return Task.CompletedTask;
    }
}
