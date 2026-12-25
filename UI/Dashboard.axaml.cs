using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using PrismPortal.Desktop.Backend;
using PrismPortal.Desktop.Core;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.UI;

public partial class Dashboard : UserControl
{
    private PrismMemberItem? _selectedPartner;
    private readonly DispatcherTimer _chatPollTimer;

    public Dashboard()
    {
        InitializeComponent();

        if (AppNavigator.Instance.CurrentUser is { } user)
        {
            UsernameText.Text = user.Username;
            UserInitialText.Text = string.IsNullOrWhiteSpace(user.Username) ? "?" : user.Username[..1].ToUpperInvariant();
            AdminPanelBtn.IsVisible = string.Equals(user.Id, PrismBackend.ADMIN_UID, StringComparison.OrdinalIgnoreCase);
            PrismBackend.UpdatePresence(user.Id, "online");

            PrismBackend.CheckLawsAccepted(user.Id, accepted => Dispatcher.UIThread.Post(() =>
            {
                if (!accepted)
                    AppNavigator.Instance.NavigateTo(AppScreen.Laws);
            }));

            PrismBackend.FetchUserProfile(user.Username, (_, avatarBase64, _) => Dispatcher.UIThread.Post(() =>
            {
                if (!string.IsNullOrWhiteSpace(avatarBase64))
                {
                    try
                    {
                        var bytes = Convert.FromBase64String(avatarBase64);
                        using var ms = new MemoryStream(bytes);
                        UserAvatarImage.Source = new Bitmap(ms);
                        UserAvatarImage.IsVisible = true;
                        UserInitialText.IsVisible = false;
                    }
                    catch { }
                }
            }));
        }

        _chatPollTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(4) };
        _chatPollTimer.Tick += (_, _) =>
        {
            if (SocialView.IsVisible && _selectedPartner != null)
                LoadConversation(_selectedPartner, scrollToBottom: false);
        };

        Loaded += (_, _) => _chatPollTimer.Start();
        Unloaded += (_, _) => _chatPollTimer.Stop();

        LoadAnnouncements();
    }

    private void OnTabAnnouncementsClick(object? sender, RoutedEventArgs e)
    {
        SwitchDashboardTab(0);
        LoadAnnouncements();
    }

    private void OnTabSocialClick(object? sender, RoutedEventArgs e)
    {
        SwitchDashboardTab(1);
        LoadMembers();
    }

    private void OnTabAccessClick(object? sender, RoutedEventArgs e)
    {
        SwitchDashboardTab(2);
        LoadAccessInfo();
    }

    private void SwitchDashboardTab(int index)
    {
        AnnouncementsView.IsVisible = index == 0;
        SocialView.IsVisible = index == 1;
        AccessView.IsVisible = index == 2;

        Button[] tabs = { TabAnnouncementsBtn, TabSocialBtn, TabAccessBtn };
        for (int i = 0; i < tabs.Length; i++)
        {
            bool active = i == index;
            tabs[i].Background = SolidColorBrush.Parse(active ? "#2D2352" : "#161426");
            tabs[i].Foreground = SolidColorBrush.Parse(active ? "#FFFFFF" : "#A59EC4");
        }
    }

    private void LoadAnnouncements()
    {
        PrismBackend.FetchAnnouncements(
            onLoaded: list => Dispatcher.UIThread.Post(() =>
            {
                AnnouncementsList.ItemsSource = list;

                if (AppNavigator.Instance.CurrentUser is { } user)
                {
                    var unseenIds = list
                        .Where(a => !a.SeenBy.Contains(user.Username))
                        .Select(a => a.Id)
                        .ToList();

                    if (unseenIds.Count > 0)
                        PrismBackend.MarkAnnouncementsSeen(unseenIds, user.Username);
                }
            }),
            onError: err => Dispatcher.UIThread.Post(() =>
            {
                AnnouncementsList.ItemsSource = new List<AnnouncementItem>
                {
                    new() { Id = 0, Tag = "HATA", Title = "Duyurular Yüklenemedi", Content = err, Date = "Şimdi" }
                };
            })
        );
    }

    private void LoadMembers()
    {
        if (AppNavigator.Instance.CurrentUser is not { } user) return;

        PrismBackend.FetchMembers(
            viewerId: user.Id,
            onLoaded: list => Dispatcher.UIThread.Post(() =>
            {
                MembersList.ItemsSource = list;
            }),
            onError: _ => { }
        );
    }

    private void LoadAccessInfo()
    {
        if (AppNavigator.Instance.CurrentUser is not { } user) return;

        PrismBackend.FetchUserAccess(user.Id, info => Dispatcher.UIThread.Post(() =>
        {
            ApplyAccessStyle(CrewAccessCard, CrewIconBox, CrewBadgeBox, CrewBadgeText, info.HasCrewAccess);
            ApplyAccessStyle(EngineAccessCard, EngineIconBox, EngineBadgeBox, EngineBadgeText, info.HasEngineAccess);
            ApplyAccessStyle(NetAccessCard, NetIconBox, NetBadgeBox, NetBadgeText, info.HasNetAccess);
        }));
    }

    private static void ApplyAccessStyle(Border card, Border iconBox, Border badgeBox, TextBlock badgeText, bool hasAccess)
    {
        var colorHex = hasAccess ? "#00E676" : "#FF4081";
        var tintHex = hasAccess ? "#2600E676" : "#26FF4081";
        var borderHex = hasAccess ? "#8800E676" : "#88FF4081";

        card.BorderBrush = SolidColorBrush.Parse(borderHex);
        iconBox.Background = SolidColorBrush.Parse(tintHex);
        iconBox.BorderBrush = SolidColorBrush.Parse(borderHex);
        badgeBox.Background = SolidColorBrush.Parse(tintHex);
        badgeText.Foreground = SolidColorBrush.Parse(colorHex);
        badgeText.Text = hasAccess ? "✓ ERİŞİM VAR" : "🔒 ERİŞİM YOK";
    }
        private void OnSelectMemberClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: PrismMemberItem member }) return;

        _selectedPartner = member;
        PartnerProfileOverlay.IsVisible = false;
        ChatPartnerName.Text = member.Username;
        ChatPartnerBio.Text = string.IsNullOrWhiteSpace(member.Bio) ? member.StatusLabel : member.Bio;

        if (member.AvatarImage != null)
        {
            ChatPartnerAvatar.Source = member.AvatarImage;
            ChatPartnerAvatar.IsVisible = true;
            ChatPartnerInitial.IsVisible = false;
        }
        else
        {
            ChatPartnerAvatar.IsVisible = false;
            ChatPartnerInitial.Text = member.InitialLetter;
            ChatPartnerInitial.IsVisible = true;
        }

        LoadConversation(member, scrollToBottom: true);
    }

    private void OnOpenPartnerProfileClick(object? sender, RoutedEventArgs e)
    {
        if (_selectedPartner == null) return;

        PopupUsername.Text = _selectedPartner.Username;
        PopupStatus.Text = _selectedPartner.StatusLabel;
        PopupBio.Text = string.IsNullOrWhiteSpace(_selectedPartner.Bio) ? "Prism Crew ekosistemi üyesi." : _selectedPartner.Bio;
        PopupFollowersText.Text = _selectedPartner.FollowersCount.ToString();
        PopupFollowingText.Text = "...";
        PopupFollowBtn.Content = _selectedPartner.IsFollowing ? "✓ Takip Ediliyor" : "+ Takip Et";

        if (_selectedPartner.AvatarImage != null)
        {
            PopupAvatar.Source = _selectedPartner.AvatarImage;
            PopupAvatar.IsVisible = true;
            PopupInitial.IsVisible = false;
        }
        else
        {
            PopupAvatar.IsVisible = false;
            PopupInitial.Text = _selectedPartner.InitialLetter;
            PopupInitial.IsVisible = true;
        }

        PartnerProfileOverlay.IsVisible = true;

        PrismBackend.FetchFollowCounts(_selectedPartner.Username, (followers, following) => Dispatcher.UIThread.Post(() =>
        {
            PopupFollowersText.Text = followers.ToString();
            PopupFollowingText.Text = following.ToString();
        }));
    }

    private void OnToggleFollowPartnerClick(object? sender, RoutedEventArgs e)
    {
        if (_selectedPartner == null || AppNavigator.Instance.CurrentUser is not { } current) return;

        PrismBackend.ToggleFollow(current.Id, _selectedPartner.UserId, isNowFollowing => Dispatcher.UIThread.Post(() =>
        {
            _selectedPartner.IsFollowing = isNowFollowing;
            PopupFollowBtn.Content = isNowFollowing ? "✓ Takip Ediliyor" : "+ Takip Et";

            PrismBackend.FetchFollowCounts(_selectedPartner.Username, (followers, following) => Dispatcher.UIThread.Post(() =>
            {
                PopupFollowersText.Text = followers.ToString();
                PopupFollowingText.Text = following.ToString();
            }));
        }));
    }

    private void OnClosePartnerProfileClick(object? sender, RoutedEventArgs e) => PartnerProfileOverlay.IsVisible = false;

    private void LoadConversation(PrismMemberItem partner, bool scrollToBottom)
    {
        if (AppNavigator.Instance.CurrentUser is not { } user) return;

        PrismBackend.FetchConversation(
            userId: user.Id,
            partnerId: partner.UserId,
            onLoaded: messages => Dispatcher.UIThread.Post(() =>
            {
                MessagesList.ItemsSource = messages;
                if (scrollToBottom)
                    ChatScroll.ScrollToEnd();
            }),
            onError: _ => { }
        );
    }

    private void OnDmInputKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            SendCurrentDm();
    }

    private void OnSendDmClick(object? sender, RoutedEventArgs e) => SendCurrentDm();

    private void SendCurrentDm()
    {
        var text = DmInputBox.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(text) || _selectedPartner == null || AppNavigator.Instance.CurrentUser is not { } user)
            return;

        DmInputBox.Text = string.Empty;

        PrismBackend.SendMessage(
            senderId: user.Id,
            receiverId: _selectedPartner.UserId,
            content: text,
            onDone: (success, _) => Dispatcher.UIThread.Post(() =>
            {
                if (success && _selectedPartner != null)
                    LoadConversation(_selectedPartner, scrollToBottom: true);
            })
        );
    }

    private void OnRefreshClick(object? sender, RoutedEventArgs e) => LoadAnnouncements();
    private void OnRefreshMembersClick(object? sender, RoutedEventArgs e) => LoadMembers();
    private void OnRefreshAccessClick(object? sender, RoutedEventArgs e) => LoadAccessInfo();
    private void OnProfileClick(object? sender, RoutedEventArgs e) => AppNavigator.Instance.NavigateTo(AppScreen.Profile);
    private void OnAdminClick(object? sender, RoutedEventArgs e) => AppNavigator.Instance.NavigateTo(AppScreen.AdminPanel);

    private void OnLogoutClick(object? sender, RoutedEventArgs e)
    {
        if (AppNavigator.Instance.CurrentUser is { } user)
            PrismBackend.UpdatePresence(user.Id, "offline");

        AppNavigator.Instance.Logout();
    }
}
