using System;
using System.Collections.Generic;
using System.Text.Json;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.Backend.Api;

public static class ContentApi
{
    public static async void FetchAnnouncements(Action<List<AnnouncementItem>> onLoaded, Action<string> onError)
    {
        try
        {
            var (code, body) = await SupabaseClient.GetRequestAsync(
                $"{SupabaseClient.SUPABASE_URL}/rest/v1/announcements?select=id,tag,title,content,date_str,seen_by&order=id.desc"
            );

            if (code == 200)
            {
                using var doc = JsonDocument.Parse(body);
                var list = new List<AnnouncementItem>();

                foreach (var obj in doc.RootElement.EnumerateArray())
                {
                    var seenUsers = new List<string>();
                    if (obj.TryGetProperty("seen_by", out var seenArr) && seenArr.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in seenArr.EnumerateArray())
                        {
                            if (item.GetString() is { } u)
                                seenUsers.Add(u);
                        }
                    }

                    list.Add(new AnnouncementItem
                    {
                        Id = obj.TryGetProperty("id", out var idProp) ? idProp.GetInt64() : 0L,
                        Tag = obj.TryGetProperty("tag", out var tagProp) ? tagProp.GetString() ?? "DUYURU" : "DUYURU",
                        Title = obj.TryGetProperty("title", out var titleProp) ? titleProp.GetString() ?? "" : "",
                        Content = obj.TryGetProperty("content", out var contProp) ? contProp.GetString() ?? "" : "",
                        Date = obj.TryGetProperty("date_str", out var dateProp) ? dateProp.GetString() ?? "" : "",
                        SeenBy = seenUsers
                    });
                }

                onLoaded(list);
            }
            else
            {
                onError($"Duyurular alınamadı ({code})");
            }
        }
        catch (Exception ex)
        {
            onError($"Bağlantı hatası: {ex.Message}");
        }
    }

    public static async void MarkAnnouncementsSeen(List<long> ids, string username)
    {
        if (ids.Count == 0 || string.IsNullOrWhiteSpace(username)) return;
        try
        {
            var payload = JsonSerializer.Serialize(new
            {
                p_ids = ids,
                p_username = username.Trim()
            });

            await SupabaseClient.PostRequestAsync(
                $"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/mark_announcements_seen",
                payload
            );
        }
        catch { }
    }

    public static async void SubmitCrashReport(string username, string deviceInfo, string report, Action<bool, string> onDone)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new
            {
                p_username = username,
                p_device = deviceInfo,
                p_report = report
            });

            var (code, _) = await SupabaseClient.PostRequestAsync(
                $"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/submit_crash_report",
                payload
            );

            onDone(code == 200, code == 200 ? "Rapor sunucuya iletildi!" : $"Gönderilemedi ({code})");
        }
        catch (Exception ex)
        {
            onDone(false, $"Gönderilemedi: {ex.Message}");
        }
    }
}
