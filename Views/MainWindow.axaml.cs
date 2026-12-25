using System.ComponentModel;
using Avalonia.Controls;
using PrismPortal.Desktop.Core;
using PrismPortal.Desktop.Core.States;
using PrismPortal.Desktop.UI;

namespace PrismPortal.Desktop.Views;

public partial class MainWindow : Window
{
    public bool AllowClose { get; set; } = false;

    public MainWindow()
    {
        InitializeComponent();

        // İlk açılış ekranını yükle
        UpdateScreen(AppNavigator.Instance.CurrentScreen);

        // AppNavigator üzerindeki ekran değişimlerini dinle
        AppNavigator.Instance.PropertyChanged += OnNavigatorPropertyChanged;

        // Çarpı butonuna basıldığında uygulamayı kapatmak yerine sistem tepsisine gizle
        Closing += OnWindowClosing;
    }

    private void OnWindowClosing(object? sender, WindowClosingEventArgs e)
    {
        if (!AllowClose)
        {
            e.Cancel = true;
            Hide();
        }
    }

    private void OnNavigatorPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppNavigator.CurrentScreen))
        {
            UpdateScreen(AppNavigator.Instance.CurrentScreen);
        }
    }

    private void UpdateScreen(AppScreen screen)
    {
        ScreenHost.Content = screen switch
        {
            AppScreen.Loading => new LoadingScreen(),
            AppScreen.Login => new Login(),
            AppScreen.RegisterCode => new RegisterCode(),
            AppScreen.Dashboard => new Dashboard(),
            AppScreen.Profile => new ProfileScreen(),
            AppScreen.Laws => new LawsScreen(),
            AppScreen.AdminPanel => new AdminPanel(),
            _ => new Login()
        };
    }
}
