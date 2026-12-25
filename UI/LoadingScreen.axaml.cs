using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using PrismPortal.Desktop.Backend;
using PrismPortal.Desktop.Core;
using PrismPortal.Desktop.Core.Service;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.UI;

public partial class LoadingScreen : UserControl
{
    public LoadingScreen()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            // Adım 1: Başlatılıyor
            LoadingStatusText.Text = "PrismPortal başlatılıyor...";
            ProgressFill.Width = 90;
            await Task.Delay(550);

            // Adım 2: Oturum kontrolü
            LoadingStatusText.Text = "Yerel oturum doğrulanıyor...";
            ProgressFill.Width = 190;
            await Task.Delay(550);

            // Adım 3: Ağ bağlantısı
            LoadingStatusText.Text = "PrismNet ağına bağlanılıyor...";
            ProgressFill.Width = 280;
            await Task.Delay(450);

            var savedUser = SessionStorage.LoadSession();
            if (savedUser != null && !string.IsNullOrEmpty(savedUser.Id))
            {
                AppNavigator.Instance.CurrentUser = savedUser;

                if (savedUser.IsVerified)
                {
                    PrismBackend.FetchUsernameById(savedUser.Id, latestUsername => Dispatcher.UIThread.Post(() =>
                    {
                        if (AppNavigator.Instance.CurrentUser is { } curr && curr.Username != latestUsername)
                        {
                            var updated = curr with { Username = latestUsername };
                            AppNavigator.Instance.CurrentUser = updated;
                            SessionStorage.SaveSession(updated);
                        }
                    }));

                    AppNavigator.Instance.NavigateTo(AppScreen.Dashboard);
                }
                else
                {
                    AppNavigator.Instance.NavigateTo(AppScreen.RegisterCode);
                }
            }
            else if (AppNavigator.Instance.CurrentScreen == AppScreen.Loading)
            {
                AppNavigator.Instance.NavigateTo(AppScreen.Login);
            }
        };
    }
}
