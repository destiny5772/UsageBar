using CommunityToolkit.Mvvm.ComponentModel;
using UsageBar.Core.Models;

namespace UsageBar.App.ViewModels;

public partial class ProviderDetailViewModel : ObservableObject
{
    [ObservableProperty]
    private UsageSnapshot? _snapshot;

    public string Title => Snapshot?.ProviderId ?? string.Empty;

    public IReadOnlyList<UsageWindow> Windows => Snapshot?.Windows ?? Array.Empty<UsageWindow>();

    public void Load(UsageSnapshot snapshot)
    {
        Snapshot = snapshot;
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(Windows));
    }
}
