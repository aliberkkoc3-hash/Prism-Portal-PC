using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PrismPortal.Desktop.Core.Service;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.Core;

public partial class AppNavigator : ObservableObject
{
    public static AppNavigator Instance { get; } = new();

    [ObservableProperty]
    private AppScreen _currentScreen = AppScreen.Loading;

    [ObservableProperty]
    private UserSession? _currentUser;

    [RelayCommand]
    public void NavigateTo(AppScreen screen)
    {
        CurrentScreen = screen;
    }

    public void LoginSuccess(UserSession user)
    {
        CurrentUser = user;
        SessionStorage.SaveSession(user);
        CurrentScreen = user.IsVerified ? AppScreen.Dashboard : AppScreen.RegisterCode;
    }

    public void Logout()
    {
        CurrentUser = null;
        SessionStorage.ClearSession();
        CurrentScreen = AppScreen.Login;
    }
}
