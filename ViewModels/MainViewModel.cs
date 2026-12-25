using CommunityToolkit.Mvvm.ComponentModel;

namespace PrismPortal.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _greeting = "Welcome to PrismPortal!";
}
