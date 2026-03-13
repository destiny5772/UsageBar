using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using UsageBar.Core.Models;

namespace UsageBar.App.Controls;

public sealed partial class UsageMeter : UserControl
{
    public static readonly DependencyProperty WindowProperty =
        DependencyProperty.Register(
            nameof(Window),
            typeof(UsageWindow),
            typeof(UsageMeter),
            new PropertyMetadata(null, OnWindowChanged));

    public UsageMeter()
    {
        InitializeComponent();
    }

    public UsageWindow? Window
    {
        get => (UsageWindow?)GetValue(WindowProperty);
        set => SetValue(WindowProperty, value);
    }

    private static void OnWindowChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        ((UsageMeter)dependencyObject).Update();
    }

    private void Update()
    {
        if (Window is null)
        {
            LabelText.Text = string.Empty;
            PercentText.Text = string.Empty;
            ResetText.Text = string.Empty;
            MeterBar.Value = 0;
            return;
        }

        LabelText.Text = Window.ShortLabel;
        PercentText.Text = $"{Window.PercentText} used";

        if (Window.ResetsAt.HasValue)
        {
            ResetText.Text = Window.ResetsAt.Value.ToLocalTime().ToString("MM-dd HH:mm");
        }
        else
        {
            ResetText.Text = Window.ResetDescription ?? string.Empty;
        }

        MeterBar.Value = Window.UsedPercent;
    }
}
