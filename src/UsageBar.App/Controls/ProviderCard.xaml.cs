using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using UsageBar.Core.Diagnostics;
using UsageBar.Core.Models;

namespace UsageBar.App.Controls;

public sealed partial class ProviderCard : UserControl
{
    public static readonly DependencyProperty StateProperty =
        DependencyProperty.Register(
            nameof(State),
            typeof(ProviderCardState),
            typeof(ProviderCard),
            new PropertyMetadata(null, OnStateChanged));

    public event EventHandler<UsageSnapshot>? CardClicked;

    public ProviderCard()
    {
        InitializeComponent();
    }

    public ProviderCardState? State
    {
        get => (ProviderCardState?)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    private static void OnStateChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        ((ProviderCard)dependencyObject).Update();
    }

    private void Update()
    {
        if (State is null)
        {
            ProviderNameText.Text = string.Empty;
            MetersItemsControl.ItemsSource = null;
            ErrorText.Visibility = Visibility.Collapsed;
            return;
        }

        ProviderNameText.Text = State.ProviderId switch
        {
            "claude-zhipu" => "Claude (GLM/Zhipu)",
            "codex" => "Codex",
            "gemini" => "Gemini",
            _ => State.ProviderId
        };

        var iconFile = State.ProviderId switch
        {
            "claude-zhipu" => "icon_claude.png",
            "codex" => "icon_codex_light.png",
            "gemini" => "icon_gemini.png",
            _ => null
        };
        ProviderIcon.Source = iconFile is not null
            ? new Microsoft.UI.Xaml.Media.Imaging.BitmapImage(new Uri($"ms-appx:///Assets/{iconFile}"))
            : null;

        MetersItemsControl.ItemsSource = State.SummaryWindows;
        var statusText = State.Snapshot.HasError
            ? State.Snapshot.Error
            : State.Snapshot.Diagnostics.Message;

        ErrorText.Text = statusText ?? string.Empty;
        ErrorText.Visibility = State.SummaryWindows.Count == 0 && !string.IsNullOrWhiteSpace(statusText)
            ? Visibility.Visible
            : Visibility.Collapsed;

        StatusDot.Fill = new SolidColorBrush(State.Snapshot.Diagnostics.Severity switch
        {
            DiagnosticSeverity.Error or DiagnosticSeverity.Fatal => Colors.OrangeRed,
            DiagnosticSeverity.Warning => Colors.Goldenrod,
            _ => Colors.LimeGreen
        });
    }

    private void OnPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (State is not null)
        {
            CardClicked?.Invoke(this, State.Snapshot);
        }
    }
}
