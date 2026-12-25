using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PrismPortal.Desktop.Backend;
using PrismPortal.Desktop.Core;
using PrismPortal.Desktop.Core.Service;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.UI;

public partial class ProfileScreen : UserControl
{
    private string _avatarBase64 = string.Empty;

    public ProfileScreen()
    {
        InitializeComponent();

        if (AppNavigator.Instance.CurrentUser is { } user)
        {
            UsernameInput.Text = user.Username;
            LoadProfileData(user.Username);
        }
    }

    private void LoadProfileData(string username)
    {
        PrismBackend.FetchUserProfile(username, (bio, remoteAvatar, engineCode) => Dispatcher.UIThread.Post(() =>
        {
            BioInput.Text = bio;
            EngineCodeText.Text = string.IsNullOrWhiteSpace(engineCode) ? "Engine Kodu: Yok" : $"Engine Kodu: {engineCode}";

            if (!string.IsNullOrWhiteSpace(remoteAvatar))
            {
                _avatarBase64 = remoteAvatar;
                ApplyAvatarBase64(remoteAvatar);
            }
        }));

        PrismBackend.FetchFollowCounts(username, (followers, following) => Dispatcher.UIThread.Post(() =>
        {
            FollowersText.Text = followers.ToString();
            FollowingText.Text = following.ToString();
        }));
    }

    private void ApplyAvatarBase64(string base64)
    {
        try
        {
            var bytes = Convert.FromBase64String(base64);
            using var ms = new MemoryStream(bytes);
            AvatarImage.Source = new Bitmap(ms);
            AvatarImage.IsVisible = true;
            AvatarPlaceholder.IsVisible = false;
        }
        catch { }
    }

    private async void OnPickAvatarClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Profil Fotoğrafı Seç",
            AllowMultiple = false,
            FileTypeFilter = new[] { FilePickerFileTypes.ImageAll }
        });

        if (files.Count > 0)
        {
            await using var stream = await files[0].OpenReadAsync();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            var bytes = ms.ToArray();

            // Supabase boyutu için 450 KB sınırı kontrolü
            if (bytes.Length > 450 * 1024)
            {
                StatusText.Text = "⚠️ Lütfen 450 KB'dan küçük bir görsel seçin.";
                StatusText.IsVisible = true;
                return;
            }

            _avatarBase64 = Convert.ToBase64String(bytes);
            ApplyAvatarBase64(_avatarBase64);
            StatusText.Text = "Fotoğraf seçildi! Kaydetmeyi unutma.";
            StatusText.IsVisible = true;
        }
    }

    private void OnSaveProfileClick(object? sender, RoutedEventArgs e)
    {
        if (AppNavigator.Instance.CurrentUser is not { } current) return;

        var newName = UsernameInput.Text?.Trim() ?? "";
        var bio = BioInput.Text?.Trim() ?? "";

        if (newName.Length < 3)
        {
            StatusText.Text = "Kullanıcı adı en az 3 karakter olmalı!";
            StatusText.IsVisible = true;
            return;
        }

        SaveBtn.IsEnabled = false;
        SaveBtn.Content = "Kaydediliyor...";

        PrismBackend.UpdateUserProfile(current.Username, newName, bio, _avatarBase64, (success, msg) => Dispatcher.UIThread.Post(() =>
        {
            SaveBtn.IsEnabled = true;
            SaveBtn.Content = "💾 Profili Kaydet";
            StatusText.Text = success ? $"✓ {msg}" : $"✕ {msg}";
            StatusText.IsVisible = true;

            if (success)
            {
                var updated = current with { Username = newName };
                AppNavigator.Instance.CurrentUser = updated;
                SessionStorage.SaveSession(updated);
            }
        }));
    }

    private void OnGridToggleChanged(object? sender, RoutedEventArgs e)
    {
        if (this.GetVisualRoot() is Window win && win.FindControl<PrismGridBackground>("BgGrid") is { } grid)
            grid.IsVisible = GridToggle.IsChecked ?? true;
    }

    private void OnNotifToggleChanged(object? sender, RoutedEventArgs e)
    {
        if (NotifToggle.IsChecked == true) PrismSyncService.Start();
        else PrismSyncService.Stop();
    }

    private void OnBackClick(object? sender, RoutedEventArgs e) => AppNavigator.Instance.NavigateTo(AppScreen.Dashboard);
    private void OnOpenLawsClick(object? sender, RoutedEventArgs e) => AppNavigator.Instance.NavigateTo(AppScreen.Laws);

    private void OnLogoutClick(object? sender, RoutedEventArgs e)
    {
        if (AppNavigator.Instance.CurrentUser is { } user)
            PrismBackend.UpdatePresence(user.Id, "offline");

        AppNavigator.Instance.Logout();
    }
}
