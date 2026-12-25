using System;
using System.Collections.Generic;
using System.Text.Json;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.Backend.Api;

public static class SocialApi
{
    public static async void FetchMembers(string viewerId, Action<List<PrismMemberItem>> onLoaded, Action<string> onError)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { p_viewer_id = viewerId.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/get_prism_members", payload);
            if (code == 200)
            {
                using var doc = JsonDocument.Parse(body);
                var list = new List<PrismMemberItem>();
                foreach (var obj in doc.RootElement.EnumerateArray())
                {
                    list.Add(new PrismMemberItem
                    {
                        UserId = obj.TryGetProperty("user_id", out var uid) ? uid.GetString() ?? "" : "",
                        Username = obj.TryGetProperty("username", out var u) ? u.GetString() ?? "" : "",
                        Bio = obj.TryGetProperty("bio", out var b) ? b.GetString() ?? "" : "",
                        AvatarBase64 = obj.TryGetProperty("avatar_base64", out var a) ? a.GetString() ?? "" : "",
                        IsFollowing = obj.TryGetProperty("is_following", out var f) && f.GetBoolean(),
                        FollowsYou = obj.TryGetProperty("follows_you", out var fy) && fy.GetBoolean(),
                        FollowersCount = obj.TryGetProperty("followers_count", out var fc) ? fc.GetInt32() : 0,
                        StatusType = obj.TryGetProperty("status_type", out var st) ? st.GetString() ?? "offline" : "offline",
                        StatusLabel = obj.TryGetProperty("status_label", out var sl) ? sl.GetString() ?? "" : "",
                        UnreadCount = obj.TryGetProperty("unread_count", out var uc) ? uc.GetInt32() : 0,
                        LastMessage = obj.TryGetProperty("last_message", out var lm) ? lm.GetString() ?? "" : "",
                        LastMessageId = obj.TryGetProperty("last_message_id", out var lmi) ? lmi.GetInt64() : 0
                    });
                }
                onLoaded(list);
            }
            else onError($"Üyeler alınamadı ({code})");
        }
        catch (Exception ex) { onError($"Bağlantı hatası: {ex.Message}"); }
    }

    public static async void FetchConversation(string userId, string partnerId, Action<List<DirectMessageItem>> onLoaded, Action<string> onError)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { p_user_id = userId.Trim(), p_partner_id = partnerId.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/get_prism_conversation", payload);
            if (code == 200)
            {
                using var doc = JsonDocument.Parse(body);
                var list = new List<DirectMessageItem>();
                foreach (var obj in doc.RootElement.EnumerateArray())
                {
                    list.Add(new DirectMessageItem
                    {
                        Id = obj.TryGetProperty("id", out var id) ? id.GetInt64() : 0,
                        SenderId = obj.TryGetProperty("sender_id", out var s) ? s.GetString() ?? "" : "",
                        ReceiverId = obj.TryGetProperty("receiver_id", out var r) ? r.GetString() ?? "" : "",
                        Content = obj.TryGetProperty("content", out var c) ? c.GetString() ?? "" : "",
                        IsRead = obj.TryGetProperty("is_read", out var ir) && ir.GetBoolean(),
                        TimeLabel = obj.TryGetProperty("time_label", out var tl) ? tl.GetString() ?? "" : "",
                        IsDeleted = obj.TryGetProperty("is_deleted", out var del) && del.GetBoolean()
                    });
                }
                onLoaded(list);
            }
            else onError($"Mesajlar alınamadı ({code})");
        }
        catch (Exception ex) { onError($"Bağlantı hatası: {ex.Message}"); }
    }

    public static async void SendMessage(string senderId, string receiverId, string content, Action<bool, string> onDone)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { p_sender_id = senderId.Trim(), p_receiver_id = receiverId.Trim(), p_content = content.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/send_prism_dm", payload);
            onDone(code == 200 && body.Trim() == "true", code == 200 && body.Trim() == "true" ? "Gönderildi" : "Mesaj gönderilemedi.");
        }
        catch (Exception ex) { onDone(false, $"Hata: {ex.Message}"); }
    }

    public static async void UpdatePresence(string userId, string state, string version = "2.0.2-desktop")
    {
        if (string.IsNullOrWhiteSpace(userId)) return;
        try
        {
            var payload = JsonSerializer.Serialize(new { p_user_id = userId.Trim(), p_state = state, p_version = version });
            await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/update_prism_presence", payload);
        }
        catch { }
    }

    public static async void FetchLatestUnreadDm(string userId, Action<long, string, string> onNewDm)
    {
        if (string.IsNullOrWhiteSpace(userId)) return;
        try
        {
            var payload = JsonSerializer.Serialize(new { p_user_id = userId.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/get_latest_unread_dm", payload);
            if (code == 200 && body.Trim() != "null" && !string.IsNullOrWhiteSpace(body))
            {
                using var doc = JsonDocument.Parse(body);
                var obj = doc.RootElement;
                var id = obj.TryGetProperty("id", out var idP) ? idP.GetInt64() : 0L;
                var sender = obj.TryGetProperty("sender_username", out var sP) ? sP.GetString() ?? "" : "";
                var content = obj.TryGetProperty("content", out var cP) ? cP.GetString() ?? "" : "";
                if (id > 0 && !string.IsNullOrEmpty(sender)) onNewDm(id, sender, content);
            }
        }
        catch { }
    }

    public static async void FetchFollowCounts(string username, Action<int, int> onLoaded)
    {
        if (string.IsNullOrWhiteSpace(username)) return;
        try
        {
            var payload = JsonSerializer.Serialize(new { p_username = username.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/get_follow_counts", payload);
            if (code == 200)
            {
                using var doc = JsonDocument.Parse(body);
                var obj = doc.RootElement;
                int followers = obj.TryGetProperty("followers", out var f) ? f.GetInt32() : 0;
                int following = obj.TryGetProperty("following", out var fg) ? fg.GetInt32() : 0;
                onLoaded(followers, following);
            }
        }
        catch { }
    }

    public static async void ToggleFollow(string followerId, string followingId, Action<bool> onResult)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { p_follower_id = followerId.Trim(), p_following_id = followingId.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync($"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/toggle_prism_follow", payload);
            if (code == 200) onResult(body.Trim() == "true");
        }
        catch { }
    }
}
