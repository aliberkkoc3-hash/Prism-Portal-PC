using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using PrismPortal.Desktop.Backend;
using PrismPortal.Desktop.Core;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.UI;

public partial class AdminPanel : UserControl
{
    private readonly ObservableCollection<RegisterCodeItem> _pendingCodes = new();
    private readonly ObservableCollection<AdminUserItem> _users = new();
    private readonly ObservableCollection<CrashReportItem> _crashes = new();
    private string _verifiedAdminPassword = string.Empty;

    public AdminPanel()
    {
        InitializeComponent();
        PendingCodesList.ItemsSource = _pendingCodes;
        UsersList.ItemsSource = _users;
        CrashList.ItemsSource = _crashes;
    }

    private string GetAdminUid()
    {
        var uid = AppNavigator.Instance.CurrentUser?.Id ?? PrismBackend.ADMIN_UID;
        return string.IsNullOrWhiteSpace(uid) ? PrismBackend.ADMIN_UID : uid;
    }

    private void OnUnlockClick(object? sender, RoutedEventArgs e)
    {
        var pass = AdminPassBox.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(pass))
        {
            LockErrorText.Text = "Lütfen yönetici şifresini gir.";
            LockErrorText.IsVisible = true;
            return;
        }

        LockErrorText.IsVisible = false;
        var uid = GetAdminUid();

        PrismBackend.VerifyAdminPassword(uid, pass, (success, msg) => Dispatcher.UIThread.Post(() =>
        {
            if (success)
            {
                _verifiedAdminPassword = pass;
                LockView.IsVisible = false;
                AdminContent.IsVisible = true;
                LoadAllData();
            }
            else
            {
                LockErrorText.Text = msg;
                LockErrorText.IsVisible = true;
            }
        }));
    }

    private void LoadAllData()
    {
        var uid = GetAdminUid();

        PrismBackend.AdminFetchCodes(uid, _verifiedAdminPassword, list => Dispatcher.UIThread.Post(() =>
        {
            _pendingCodes.Clear();
            foreach (var item in list.Where(c => !c.IsVerified))
                _pendingCodes.Add(item);
        }), _ => { });

        PrismBackend.AdminFetchUsers(uid, _verifiedAdminPassword, list => Dispatcher.UIThread.Post(() =>
        {
            _users.Clear();
            foreach (var u in list)
                _users.Add(u);
        }), _ => { });

        PrismBackend.AdminFetchCrashReports(uid, _verifiedAdminPassword, list => Dispatcher.UIThread.Post(() =>
        {
            _crashes.Clear();
            foreach (var c in list)
                _crashes.Add(c);
            Tab3Btn.Content = $"🐞 Hata ({_crashes.Count})";
        }), _ => { });
    }

    private void SelectTab(int index)
    {
        Tab0View.IsVisible = index == 0;
        Tab1View.IsVisible = index == 1;
        Tab2View.IsVisible = index == 2;
        Tab3View.IsVisible = index == 3;
        Tab4View.IsVisible = index == 4;

        Button[] btns = { Tab0Btn, Tab1Btn, Tab2Btn, Tab3Btn, Tab4Btn };
        string[] activeColors = { "#7C4DFF", "#00E676", "#7C4DFF", "#FF4081", "#00E5FF" };

        for (int i = 0; i < btns.Length; i++)
        {
            bool active = i == index;
            btns[i].Background = SolidColorBrush.Parse(active ? activeColors[i] : "#1A1829");
            btns[i].Foreground = SolidColorBrush.Parse(active && (i == 1 || i == 4) ? "#000000" : (active ? "#FFFFFF" : "#A59EC4"));
        }
    }

    private void OnTab0Click(object? sender, RoutedEventArgs e) => SelectTab(0);
    private void OnTab1Click(object? sender, RoutedEventArgs e) => SelectTab(1);
    private void OnTab2Click(object? sender, RoutedEventArgs e) => SelectTab(2);
    private void OnTab3Click(object? sender, RoutedEventArgs e) => SelectTab(3);
    private void OnTab4Click(object? sender, RoutedEventArgs e) => SelectTab(4);
    private void OnRefreshAllClick(object? sender, RoutedEventArgs e) => LoadAllData();

    private void OnApproveCodeClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: RegisterCodeItem item }) return;
        PrismBackend.AdminApproveUser(GetAdminUid(), _verifiedAdminPassword, item.Id, (success, _) => Dispatcher.UIThread.Post(() =>
        {
            if (success) _pendingCodes.Remove(item);
        }));
    }

    private void OnToggleBanClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: AdminUserItem user }) return;
        var action = user.IsBanned ? "unban" : "ban";
        var reason = user.IsBanned ? "" : "Yönetici tarafından yasaklandı";

        PrismBackend.AdminManageUser(GetAdminUid(), _verifiedAdminPassword, user.UserId, action, reason, (success, _) => Dispatcher.UIThread.Post(() =>
        {
            if (success) LoadAllData();
        }));
    }

    private void OnPublishClick(object? sender, RoutedEventArgs e)
    {
        var tag = string.IsNullOrWhiteSpace(TagInput.Text) ? "DUYURU" : TagInput.Text.Trim();
        var title = TitleInput.Text?.Trim() ?? "";
        var body = BodyInput.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(body)) return;

        PrismBackend.AdminPublishAnnouncement(GetAdminUid(), _verifiedAdminPassword, tag, title, body, DateTime.Now.ToString("dd.MM.yyyy HH:mm"), (success, msg) => Dispatcher.UIThread.Post(() =>
        {
            PublishStatusText.Text = success ? $"✓ {msg}" : $"✕ {msg}";
            PublishStatusText.IsVisible = true;
            if (success) { TitleInput.Text = ""; BodyInput.Text = ""; }
        }));
    }

    private void OnPublishOtaClick(object? sender, RoutedEventArgs e)
    {
        var ver = OtaVersionInput.Text?.Trim() ?? "";
        var url = OtaUrlInput.Text?.Trim() ?? "";
        var notes = OtaNotesInput.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(ver) || string.IsNullOrEmpty(url)) return;

        PrismBackend.AdminPublishRelease(GetAdminUid(), _verifiedAdminPassword, ver, url, notes, 3, (success, msg) => Dispatcher.UIThread.Post(() =>
        {
            OtaStatusText.Text = success ? $"✓ {msg}" : $"✕ {msg}";
            OtaStatusText.IsVisible = true;
            if (success) { OtaVersionInput.Text = ""; OtaUrlInput.Text = ""; OtaNotesInput.Text = ""; }
        }));
    }

    private void OnBackClick(object? sender, RoutedEventArgs e) => AppNavigator.Instance.NavigateTo(AppScreen.Dashboard);
}