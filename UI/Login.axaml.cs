using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using PrismPortal.Desktop.Backend;
using PrismPortal.Desktop.Core;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.UI;

public partial class Login : UserControl
{
    private bool _isRegisterMode = false;

    public Login()
    {
        InitializeComponent();
        UsernameBox.Watermark = "E-posta Adresi";
    }

    private void OnToggleModeClick(object? sender, RoutedEventArgs e)
    {
        _isRegisterMode = !_isRegisterMode;
        ErrorText.IsVisible = false;

        EmailBox.IsVisible = _isRegisterMode;
        UsernameBox.Watermark = _isRegisterMode ? "Kullanıcı Adı" : "E-posta Adresi";
        TitleText.Text = _isRegisterMode ? "Aramıza Katıl" : "Tekrar Hoş Geldin";
        SubtitleText.Text = _isRegisterMode ? "Yeni Prism hesabı oluştur" : "Devam etmek için Prism hesabınla oturum aç";
        ActionBtn.Content = _isRegisterMode ? "Kayıt Ol" : "Giriş Yap";
        ToggleModeBtn.Content = _isRegisterMode ? "Zaten hesabın var mı? Giriş Yap" : "Hesabın yok mu? Yeni hesap oluştur";
    }

    private void OnSubmitClick(object? sender, RoutedEventArgs e)
    {
        var firstInput = UsernameBox.Text?.Trim() ?? "";
        var emailInput = EmailBox.Text?.Trim() ?? "";
        var password = PasswordBox.Text ?? "";

        if (string.IsNullOrEmpty(firstInput) || string.IsNullOrEmpty(password) || (_isRegisterMode && string.IsNullOrEmpty(emailInput)))
        {
            ShowError("Lütfen tüm alanları eksiksiz doldur.");
            return;
        }

        SetLoading(true);

        if (_isRegisterMode)
        {
            PrismBackend.Register(
                username: firstInput,
                email: emailInput,
                password: password,
                onNeedsCode: (uid, uname, token) => Dispatcher.UIThread.Post(() =>
                {
                    SetLoading(false);
                    AppNavigator.Instance.LoginSuccess(new UserSession(uid, uname, emailInput, token, IsVerified: false));
                }),
                onError: err => Dispatcher.UIThread.Post(() =>
                {
                    SetLoading(false);
                    ShowError(err);
                })
            );
        }
        else
        {
            PrismBackend.Login(
                email: firstInput,
                password: password,
                onSuccess: (uid, uname) => Dispatcher.UIThread.Post(() =>
                {
                    SetLoading(false);
                    bool isAdmin = uid == PrismBackend.ADMIN_UID;
                    AppNavigator.Instance.LoginSuccess(new UserSession(uid, uname, firstInput, IsVerified: true, IsAdmin: isAdmin));
                }),
                onNeedsCode: (uid, uname, token) => Dispatcher.UIThread.Post(() =>
                {
                    SetLoading(false);
                    AppNavigator.Instance.LoginSuccess(new UserSession(uid, uname, firstInput, token, IsVerified: false));
                }),
                onError: err => Dispatcher.UIThread.Post(() =>
                {
                    SetLoading(false);
                    ShowError(err);
                })
            );
        }
    }

    private void SetLoading(bool isLoading)
    {
        ActionBtn.IsEnabled = !isLoading;
        ActionBtn.Content = isLoading ? "Bağlanıyor..." : (_isRegisterMode ? "Kayıt Ol" : "Giriş Yap");
        if (isLoading) ErrorText.IsVisible = false;
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.IsVisible = true;
    }
}
