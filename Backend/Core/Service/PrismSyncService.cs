using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Avalonia.Threading;
using PrismPortal.Desktop.Backend;

namespace PrismPortal.Desktop.Core.Service;

public static class PrismSyncService
{
    private static DispatcherTimer? _syncTimer;
    private static long _lastAnnouncementId = -1;
    private static long _lastDmId = -1;

    /// <summary>
    /// Uygulama açıldığında 20 saniyede bir çalışan arka plan senkronizasyon motorunu başlatır.
    /// </summary>
    public static void Start()
    {
        if (_syncTimer != null) return;

        _syncTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(20)
        };
        _syncTimer.Tick += (_, _) => RunSyncCycle();
        _syncTimer.Start();

        // İlk kontrolü beklemeden hemen çalıştır
        RunSyncCycle();
    }

    public static void Stop()
    {
        _syncTimer?.Stop();
        _syncTimer = null;
    }

    public static void RunSyncCycle()
    {
        var user = AppNavigator.Instance.CurrentUser;
        if (user == null || !user.IsVerified) return;

        // 1. Kullanıcının çevrimiçi (online) durumunu sunucuda tazele
        PrismBackend.UpdatePresence(user.Id, "online");

        // 2. Yeni duyuruları kontrol et
        PrismBackend.FetchAnnouncements(
            onLoaded: list =>
            {
                if (list.Count == 0) return;
                var latest = list.First();

                // İlk açılışta mevcut en son duyuruyu referans al (eski duyurular için bildirim atma)
                if (_lastAnnouncementId == -1)
                {
                    _lastAnnouncementId = latest.Id;
                }
                else if (latest.Id > _lastAnnouncementId)
                {
                    _lastAnnouncementId = latest.Id;
                    ShowWindowsNotification($"📢 {latest.Title}", latest.Content);
                }
            },
            onError: _ => { }
        );

        // 3. Okunmamış yeni DM (özel mesaj) var mı kontrol et
        PrismBackend.FetchLatestUnreadDm(
            userId: user.Id,
            onNewDm: (dmId, sender, content) =>
            {
                if (dmId > _lastDmId)
                {
                    _lastDmId = dmId;
                    ShowWindowsNotification($"💬 {sender} mesaj gönderdi", content);
                }
            }
        );
    }

    /// <summary>
    /// Ekstra NuGet paketine gerek duymadan doğrudan Windows'un yerleşik Toast bildirim sistemini tetikler.
    /// </summary>
    public static void ShowWindowsNotification(string title, string message)
    {
        try
        {
            var safeTitle = EscapeXml(title);
            var safeMsg = EscapeXml(message);

            var psScript = $@"
[Windows.UI.Notifications.ToastNotificationManager, Windows.UI.Notifications, ContentType = WindowsRuntime] | Out-Null
[Windows.Data.Xml.Dom.XmlDocument, Windows.Data.Xml.Dom.XmlDocument, ContentType = WindowsRuntime] | Out-Null
$xml = New-Object Windows.Data.Xml.Dom.XmlDocument
$xml.LoadXml('<toast><visual><binding template=""ToastGeneric""><text>{safeTitle}</text><text>{safeMsg}</text></binding></visual></toast>')
$toast = [Windows.UI.Notifications.ToastNotification]::new($xml)
[Windows.UI.Notifications.ToastNotificationManager]::CreateToastNotifier('PrismPortal').Show($toast)
";
            var psi = new ProcessStartInfo
            {
                FileName = "powershell",
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{psScript.Replace("\"", "\\\"")}\"",
                CreateNoWindow = true,
                UseShellExecute = false
            };
            Process.Start(psi);
        }
        catch { }
    }

    private static string EscapeXml(string text) =>
        text.Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&apos;");
}
