using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using PrismPortal.Desktop.Backend;
using PrismPortal.Desktop.Core;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.UI;

public partial class RegisterCode : UserControl
{
    public RegisterCode()
    {
        InitializeComponent();

        if (AppNavigator.Instance.CurrentUser is { } user)
            InfoText.Text = $"Merhaba {user.Username}, hesabını aktifleştirmek için yöneticiden aldığın 6 haneli onay kodunu gir.";
    }

    private void OnVerifyClick(object? sender, RoutedEventArgs e)
    {
        var code = CodeBox.Text?.Trim() ?? "";

        if (code.Length != 6)
        {
            ShowError("Lütfen eksiksiz 6 haneli doğrulama kodunu gir.");
            return;
        }

        if (AppNavigator.Instance.CurrentUser is not { } current)
        {
            ShowError("Oturum bilgisi bulunamadı, lütfen tekrar giriş yap.");
            return;
        }

        SetLoading(true);

        PrismBackend.VerifyRegisterCode(
            userId: current.Id,
            username: current.Username,
            inputCode: code,
            onVerified: (uid, uname) => Dispatcher.UIThread.Post(() =>
            {
                SetLoading(false);
                AppNavigator.Instance.CurrentUser = current with { Username = uname, IsVerified = true };
                AppNavigator.Instance.NavigateTo(AppScreen.Dashboard);
            }),
            onError: err => Dispatcher.UIThread.Post(() =>
            {
                SetLoading(false);
                ShowError(err);
            })
        );
    }

    private void SetLoading(bool isLoading)
    {
        if (this.FindControl<Button>("VerifyBtn") is { } btn)
        {
            btn.IsEnabled = !isLoading;
            btn.Content = isLoading ? "Doğrulanıyor..." : "Kodu Doğrula ve Devam Et";
        }
        if (isLoading) ErrorText.IsVisible = false;
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.IsVisible = true;
    }

    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        AppNavigator.Instance.Logout();
    }
}
