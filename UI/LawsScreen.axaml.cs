using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform;
using Avalonia.Threading;
using PrismPortal.Desktop.Backend;
using PrismPortal.Desktop.Core;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.UI;

public partial class LawsScreen : UserControl
{
    public LawsScreen()
    {
        InitializeComponent();
        LoadLawsFromAsset();

        if (AppNavigator.Instance.CurrentUser is { } user)
        {
            PrismBackend.CheckLawsAccepted(user.Id, accepted => Dispatcher.UIThread.Post(() =>
            {
                if (accepted)
                {
                    AcceptBar.IsVisible = false;
                    ReadOnlyBar.IsVisible = true;
                }
            }));
        }
    }

    private void LoadLawsFromAsset()
    {
        try
        {
            using var stream = AssetLoader.Open(new Uri("avares://PrismPortal.Desktop/Assets/prism_laws.json"));
            using var reader = new StreamReader(stream);
            var json = reader.ReadToEnd();
            var chapters = JsonSerializer.Deserialize<List<LawChapter>>(json);
            if (chapters != null)
                ChaptersList.ItemsSource = chapters;
        }
        catch { }
    }

    private void OnAcceptLawsClick(object? sender, RoutedEventArgs e)
    {
        if (AcceptCheckBox.IsChecked != true || AppNavigator.Instance.CurrentUser is not { } user)
            return;

        ConfirmLawsBtn.IsEnabled = false;
        ConfirmLawsBtn.Content = "Onaylanıyor...";

        PrismBackend.AcceptPrismLaws(user.Id, (success, _) => Dispatcher.UIThread.Post(() =>
        {
            ConfirmLawsBtn.IsEnabled = true;
            ConfirmLawsBtn.Content = "⚖️ Onayla ve Devam Et";

            if (success)
                AppNavigator.Instance.NavigateTo(AppScreen.Dashboard);
        }));
    }

    private void OnBackToDashboardClick(object? sender, RoutedEventArgs e) => AppNavigator.Instance.NavigateTo(AppScreen.Dashboard);
}
