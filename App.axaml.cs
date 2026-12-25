using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using PrismPortal.Desktop.Backend;
using PrismPortal.Desktop.Core;
using PrismPortal.Desktop.Core.Service;
using PrismPortal.Desktop.ViewModels;
using PrismPortal.Desktop.Views;

namespace PrismPortal.Desktop;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Pencere gizlendiğinde uygulamanın kapanmasını önle
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(),
            };

            // 20 saniyelik arka plan duyuru, DM ve çevrimiçi senkronizasyon motorunu başlat
            PrismSyncService.Start();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void ShowMainWindow()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: MainWindow win })
        {
            win.Show();
            win.WindowState = WindowState.Normal;
            win.Activate();
        }
    }

    private void OnTrayIconClicked(object? sender, EventArgs e) => ShowMainWindow();

    private void OnTrayOpenClick(object? sender, EventArgs e) => ShowMainWindow();

    private void OnTraySyncClick(object? sender, EventArgs e) => PrismSyncService.RunSyncCycle();

    private void OnTrayExitClick(object? sender, EventArgs e)
    {
        if (AppNavigator.Instance.CurrentUser is { } user)
            PrismBackend.UpdatePresence(user.Id, "offline");

        PrismSyncService.Stop();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow is MainWindow win)
                win.AllowClose = true;

            desktop.Shutdown();
        }
    }
}
