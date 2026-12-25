using System;
using System.Text.Json;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.Backend.Api;

public static class ProfileApi
{
    public static async void FetchUsernameById(string userId, Action<string> onSynced)
    {
        if (string.IsNullOrWhiteSpace(userId)) return;
        try
        {
            var payload = JsonSerializer.Serialize(new { p_user_id = userId.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/get_username_by_id", payload);
            if (code == 200)
            {
                var clean = body.Trim().Trim('"');
                if (!string.IsNullOrEmpty(clean)) onSynced(clean);
            }
        }
        catch { }
    }

    public static async void FetchUserProfile(string username, Action<string, string, string> onLoaded)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { p_username = username.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/get_prism_profile", payload);
            if (code == 200)
            {
                using var doc = JsonDocument.Parse(body);
                var obj = doc.RootElement;
                var bio = obj.TryGetProperty("bio", out var b) ? b.GetString() ?? "Prism Crew ekosistemi üyesi." : "Prism Crew ekosistemi üyesi.";
                var avatar = obj.TryGetProperty("avatar_base64", out var a) ? a.GetString() ?? "" : "";
                var engineCode = obj.TryGetProperty("engine_code", out var e) ? e.GetString() ?? "" : "";
                onLoaded(bio, avatar, engineCode);
            }
        }
        catch { }
    }

    public static async void FetchUserAccess(string userId, Action<UserAccessInfo> onLoaded)
    {
        if (string.IsNullOrWhiteSpace(userId)) return;
        try
        {
            var payload = JsonSerializer.Serialize(new { p_user_id = userId.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/get_prism_user_access", payload);
            if (code == 200)
            {
                using var doc = JsonDocument.Parse(body);
                var obj = doc.RootElement;
                onLoaded(new UserAccessInfo
                {
                    HasCrewAccess = obj.TryGetProperty("has_crew_access", out var c) && c.GetBoolean(),
                    HasEngineAccess = obj.TryGetProperty("has_engine_access", out var e) && e.GetBoolean(),
                    HasNetAccess = obj.TryGetProperty("has_net_access", out var n) && n.GetBoolean()
                });
            }
        }
        catch { }
    }

    public static async void UpdateUserProfile(string oldUsername, string newUsername, string bio, string avatarBase64, Action<bool, string> onDone)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new
            {
                p_old_username = oldUsername.Trim(),
                p_new_username = newUsername.Trim(),
                p_bio = bio.Trim(),
                p_avatar_base64 = avatarBase64
            });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/update_prism_profile", payload);
            if (code == 200 && body.Trim() == "true")
                onDone(true, "Profilin başarıyla güncellendi!");
            else
                onDone(false, "Güncellenemedi (Kullanıcı adı en az 3 karakter olmalı).");
        }
        catch (Exception ex) { onDone(false, $"Bağlantı hatası: {ex.Message}"); }
    }

    public static async void CheckLawsAccepted(string userId, Action<bool> onResult)
    {
        if (string.IsNullOrWhiteSpace(userId)) return;
        try
        {
            var payload = JsonSerializer.Serialize(new { p_user_id = userId.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/check_prism_laws", payload);
            if (code == 200) onResult(body.Trim() == "true");
        }
        catch { }
    }

    public static async void AcceptPrismLaws(string userId, Action<bool, string> onDone)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { p_user_id = userId.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/accept_prism_laws", payload);
            onDone(code == 200 && body.Trim() == "true", "Kurallar onaylandı.");
        }
        catch (Exception ex) { onDone(false, $"Hata: {ex.Message}"); }
    }
}
