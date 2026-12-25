using System.Collections.Generic;

namespace PrismPortal.Desktop.Core.States;

public enum AppScreen
{
    Loading,
    Login,
    RegisterCode,
    Laws,
    Dashboard,
    Profile,
    AdminPanel
}

public record UserSession(
    string Id,
    string Username,
    string Email,
    string AccessToken = "",
    bool IsVerified = false,
    bool IsAdmin = false
);

public class UserAccessInfo
{
    public bool HasCrewAccess { get; set; }
    public bool HasEngineAccess { get; set; }
    public bool HasNetAccess { get; set; }
}

public class AnnouncementItem
{
    public long Id { get; set; }
    public string Tag { get; set; } = "DUYURU";
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public List<string> SeenBy { get; set; } = new();

    public string StatusBadge => SeenBy.Count > 0 ? $"✓✓ Görüldü ({SeenBy.Count})" : "✓ Gönderildi";

    // Etikete göre dinamik neon rozet renkleri
    public string TagBgColor => Tag.ToUpperInvariant() switch
    {
        "ÖNEMLİ" or "ONEMLI" => "#33FF4081",
        "YENİ" or "YENI" => "#3300E5FF",
        "GÜNCELLEME" => "#3300E676",
        _ => "#338A5CFF"
    };

    public string TagTextColor => Tag.ToUpperInvariant() switch
    {
        "ÖNEMLİ" or "ONEMLI" => "#FF80AB",
        "YENİ" or "YENI" => "#84FFFF",
        "GÜNCELLEME" => "#69F0AE",
        _ => "#D1C4E9"
    };
}


public class RegisterCodeItem
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsVerified { get; set; }
}

public class LawRule
{
    [System.Text.Json.Serialization.JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [System.Text.Json.Serialization.JsonPropertyName("desc")]
    public string Desc { get; set; } = string.Empty;
}

public class LawChapter
{
    [System.Text.Json.Serialization.JsonPropertyName("chapter")]
    public string Chapter { get; set; } = string.Empty;

    [System.Text.Json.Serialization.JsonPropertyName("rules")]
    public List<LawRule> Rules { get; set; } = new();
}

public class AdminUserItem
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string AppVersion { get; set; } = "2.0.2";
    public bool AcceptedLaws { get; set; }
    public bool IsBanned { get; set; }
    public string BanReason { get; set; } = string.Empty;

    public string StatusText => IsBanned ? $"🚫 Banlı ({BanReason})" : $"v{AppVersion} • {(AcceptedLaws ? "Kurallar Onaylı" : "Kurallar Bekliyor")}";
    public string BanButtonText => IsBanned ? "Banı Kaldır" : "Yasakla";
}

public class CrashReportItem
{
    public long Id { get; set; }
    public string Username { get; set; } = "Anonim";
    public string DeviceInfo { get; set; } = string.Empty;
    public string Report { get; set; } = string.Empty;
    public string DateStr { get; set; } = string.Empty;
}

public class PrismMemberItem
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string AvatarBase64 { get; set; } = string.Empty;
    public bool IsFollowing { get; set; }
    public bool FollowsYou { get; set; }
    public int FollowersCount { get; set; }
    public string StatusType { get; set; } = "offline";
    public string StatusLabel { get; set; } = "";
    public bool IsOutdated { get; set; }
    public int UnreadCount { get; set; }
    public string LastMessage { get; set; } = string.Empty;
    public long LastMessageId { get; set; }

    public bool HasUnread => UnreadCount > 0;
    public string InitialLetter => string.IsNullOrWhiteSpace(Username) ? "?" : Username[..1].ToUpperInvariant();
    public string StatusDotColor => StatusType == "online" ? "#00E676" : "#6E688A";

    private Avalonia.Media.Imaging.Bitmap? _cachedAvatar;
    public Avalonia.Media.Imaging.Bitmap? AvatarImage
    {
        get
        {
            if (_cachedAvatar != null) return _cachedAvatar;
            if (string.IsNullOrWhiteSpace(AvatarBase64)) return null;
            try
            {
                var bytes = System.Convert.FromBase64String(AvatarBase64);
                using var ms = new System.IO.MemoryStream(bytes);
                _cachedAvatar = new Avalonia.Media.Imaging.Bitmap(ms);
                return _cachedAvatar;
            }
            catch { return null; }
        }
    }
    public bool HasAvatar => AvatarImage != null;
    public bool NoAvatar => AvatarImage == null;
}


public class DirectMessageItem
{
    public long Id { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string ReceiverId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public string TimeLabel { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }

    // Arayüz hizalama ve renk yardımcıları
    public bool IsMine => SenderId == AppNavigator.Instance.CurrentUser?.Id;
    public Avalonia.Layout.HorizontalAlignment BubbleAlignment => IsMine ? Avalonia.Layout.HorizontalAlignment.Right : Avalonia.Layout.HorizontalAlignment.Left;
    public string BubbleColor => IsMine ? "#4A2C8A" : "#1D1B30";
    public string ReadTick => IsMine ? (IsRead ? "✓✓" : "✓") : "";
}

public class AppReleaseInfo
{
    public string VersionName { get; set; } = string.Empty;
    public string ApkUrl { get; set; } = string.Empty;
    public string ReleaseNotes { get; set; } = string.Empty;
    public int DeadlineDays { get; set; } = 3;
}
