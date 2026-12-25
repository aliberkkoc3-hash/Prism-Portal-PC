using System;
using System.Collections.Generic;
using System.Text.Json;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.Backend.Api;

public static class AdminApi
{
    public static async void VerifyAdminPassword(string adminUid, string password, Action<bool, string> onDone)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { p_admin_uid = adminUid, p_password = password });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/verify_admin_password", payload);
            if (code == 200 && body.Trim() == "true")
                onDone(true, "Admin yetkisi doğrulandı!");
            else
                onDone(false, "Hatalı Admin Şifresi veya Yetkisiz UID!");
        }
        catch (Exception ex) { onDone(false, $"Bağlantı hatası: {ex.Message}"); }
    }

    public static async void AdminFetchCodes(string adminUid, string adminPassword, Action<List<RegisterCodeItem>> onLoaded, Action<string> onError)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { p_admin_uid = adminUid, p_password = adminPassword });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/admin_get_register_codes", payload);
            if (code == 200)
            {
                using var doc = JsonDocument.Parse(body);
                var list = new List<RegisterCodeItem>();
                foreach (var obj in doc.RootElement.EnumerateArray())
                {
                    list.Add(new RegisterCodeItem
                    {
                        Id = obj.TryGetProperty("id", out var id) ? id.GetInt64() : 0,
                        Username = obj.TryGetProperty("username", out var u) ? u.GetString() ?? "" : "",
                        Email = obj.TryGetProperty("email", out var e) ? e.GetString() ?? "" : "",
                        Code = obj.TryGetProperty("code", out var c) ? c.GetString() ?? "" : "",
                        IsVerified = obj.TryGetProperty("is_verified", out var v) && v.GetBoolean()
                    });
                }
                onLoaded(list);
            }
            else onError($"Kodlar alınamadı ({code})");
        }
        catch (Exception ex) { onError($"Hata: {ex.Message}"); }
    }

    public static async void AdminApproveUser(string adminUid, string adminPassword, long codeId, Action<bool, string> onDone)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { p_admin_uid = adminUid, p_password = adminPassword, p_code_id = codeId });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/admin_approve_user", payload);
            onDone(code == 200 && body.Trim() == "true", code == 200 && body.Trim() == "true" ? "Kullanıcı onaylandı!" : "Onaylama başarısız.");
        }
        catch (Exception ex) { onDone(false, $"Hata: {ex.Message}"); }
    }

    public static async void AdminPublishAnnouncement(string adminUid, string adminPassword, string tag, string title, string content, string date, Action<bool, string> onDone)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new
            {
                p_admin_uid = adminUid,
                p_password = adminPassword,
                p_tag = tag,
                p_title = title,
                p_content = content,
                p_date = date
            });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/admin_add_announcement", payload);
            onDone(code == 200 && body.Trim() == "true", code == 200 && body.Trim() == "true" ? "Duyuru canlı olarak yayınlandı!" : "Duyuru yayınlanamadı.");
        }
        catch (Exception ex) { onDone(false, $"Hata: {ex.Message}"); }
    }

    public static async void AdminFetchUsers(string adminUid, string adminPassword, Action<List<AdminUserItem>> onLoaded, Action<string> onError)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { p_admin_uid = adminUid, p_password = adminPassword });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/admin_get_all_users", payload);
            if (code == 200)
            {
                using var doc = JsonDocument.Parse(body);
                var list = new List<AdminUserItem>();
                foreach (var obj in doc.RootElement.EnumerateArray())
                {
                    list.Add(new AdminUserItem
                    {
                        UserId = obj.TryGetProperty("user_id", out var uid) ? uid.GetString() ?? "" : "",
                        Username = obj.TryGetProperty("username", out var u) ? u.GetString() ?? "" : "",
                        Bio = obj.TryGetProperty("bio", out var b) ? b.GetString() ?? "" : "",
                        AppVersion = obj.TryGetProperty("app_version", out var v) ? v.GetString() ?? "2.0.2" : "2.0.2",
                        AcceptedLaws = obj.TryGetProperty("accepted_laws", out var l) && l.GetBoolean(),
                        IsBanned = obj.TryGetProperty("is_banned", out var ban) && ban.GetBoolean(),
                        BanReason = obj.TryGetProperty("ban_reason", out var r) ? r.GetString() ?? "" : ""
                    });
                }
                onLoaded(list);
            }
            else onError($"Üyeler alınamadı ({code})");
        }
        catch (Exception ex) { onError($"Hata: {ex.Message}"); }
    }

    public static async void AdminManageUser(string adminUid, string adminPassword, string targetUid, string action, string value, Action<bool, string> onDone)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new
            {
                p_admin_uid = adminUid,
                p_password = adminPassword,
                p_target_uid = targetUid,
                p_action = action,
                p_value = value
            });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/admin_manage_user", payload);
            onDone(code == 200 && body.Trim() == "true", code == 200 && body.Trim() == "true" ? "İşlem başarıyla uygulandı!" : "İşlem başarısız.");
        }
        catch (Exception ex) { onDone(false, $"Hata: {ex.Message}"); }
    }

        public static async void AdminFetchCrashReports(string adminUid, string adminPassword, Action<List<CrashReportItem>> onLoaded, Action<string> onError)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { p_admin_uid = adminUid, p_password = adminPassword });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/admin_get_crash_reports", payload);
            if (code == 200)
            {
                using var doc = JsonDocument.Parse(body);
                var list = new List<CrashReportItem>();
                foreach (var obj in doc.RootElement.EnumerateArray())
                {
                    list.Add(new CrashReportItem
                    {
                        Id = obj.TryGetProperty("id", out var id) ? id.GetInt64() : 0,
                        Username = obj.TryGetProperty("username", out var u) ? u.GetString() ?? "Anonim" : "Anonim",
                        DeviceInfo = obj.TryGetProperty("device_info", out var d) ? d.GetString() ?? "" : "",
                        Report = obj.TryGetProperty("report", out var r) ? r.GetString() ?? "" : "",
                        DateStr = obj.TryGetProperty("date_str", out var dt) ? dt.GetString() ?? "" : ""
                    });
                }
                onLoaded(list);
            }
            else onError($"Raporlar alınamadı ({code})");
        }
        catch (Exception ex) { onError($"Hata: {ex.Message}"); }
    }

    public static async void AdminPublishRelease(string adminUid, string adminPassword, string version, string apkUrl, string notes, int deadlineDays, Action<bool, string> onDone)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new
            {
                p_admin_uid = adminUid,
                p_password = adminPassword,
                p_version = version,
                p_apk_url = apkUrl,
                p_notes = notes,
                p_deadline_days = Math.Clamp(deadlineDays, 1, 4)
            });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/admin_publish_release", payload);
            onDone(code == 200 && body.Trim() == "true", code == 200 && body.Trim() == "true" ? $"Yeni sürüm ({version}) OTA olarak yayınlandı!" : "Sürüm yayınlanamadı.");
        }
        catch (Exception ex) { onDone(false, $"Hata: {ex.Message}"); }
    }
}