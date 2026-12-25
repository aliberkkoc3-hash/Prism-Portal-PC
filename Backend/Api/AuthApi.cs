using System;
using System.Text.Json;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.Backend.Api;

public static class AuthApi
{
    public static async void Login(string email, string password, Action<string, string> onSuccess, Action<string, string, string> onNeedsCode, Action<string> onError)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { email = email.Trim(), password = password.Trim() });
            var (code, body) = await SupabaseClient.PostRequestAsync(
                $"{SupabaseClient.SUPABASE_URL}/auth/v1/token?grant_type=password",
                payload
            );

            if (code == 200)
            {
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                var user = root.GetProperty("user");
                var uid = user.GetProperty("id").GetString() ?? "";
                var token = root.TryGetProperty("access_token", out var tokProp) ? tokProp.GetString() ?? "" : "";

                string uname = "";
                if (user.TryGetProperty("user_metadata", out var meta) && meta.TryGetProperty("username", out var uProp))
                    uname = uProp.GetString() ?? "";
                if (string.IsNullOrEmpty(uname))
                    uname = email.Contains('@') ? email.Split('@')[0] : email;

                var checkPayload = JsonSerializer.Serialize(new { p_user_id = uid });
                var (checkCode, checkBody) = await SupabaseClient.PostRequestAsync(
                    $"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/check_prism_access",
                    checkPayload
                );

                if (checkCode == 200)
                {
                    var status = checkBody.Trim().Trim('"');
                    if (status == "OK")
                    {
                        ProfileApi.FetchUsernameById(uid, realUsername =>
                        {
                            var finalName = string.IsNullOrWhiteSpace(realUsername) ? uname : realUsername;
                            onSuccess(uid, finalName);
                        });
                    }
                    else if (status == "NEEDS_CODE")
                        onNeedsCode(uid, uname, token);
                    else if (status.StartsWith("BANNED:"))
                        onError($"Hesabınız askıya alındı: {status.Substring("BANNED:".Length).Trim()}");
                    else
                        onError($"Erişim yetkisi reddedildi ({status}).");
                }
                else
                {
                    onError($"Yetki kontrolü başarısız ({checkCode})");
                }
            }
            else
            {
                onError("E-posta veya şifre hatalı!");
            }
        }
        catch (Exception ex)
        {
            onError($"Bağlantı hatası: {ex.Message}");
        }
    }

    public static async void Register(string username, string email, string password, Action<string, string, string> onNeedsCode, Action<string> onError)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new
            {
                p_username = username.Trim(),
                p_email = email.Trim(),
                p_password = password.Trim()
            });

            var (code, body) = await SupabaseClient.PostRequestAsync(
                $"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/register_prism_user",
                payload
            );

            if (code == 200)
            {
                var raw = body.Trim();
                if (raw.StartsWith("{"))
                {
                    using var doc = JsonDocument.Parse(raw);
                    var root = doc.RootElement;
                    var uid = root.TryGetProperty("user_id", out var uIdProp) ? uIdProp.GetString() ?? "" : "";
                    var uname = root.TryGetProperty("username", out var uNameProp) ? uNameProp.GetString() ?? "" : "";
                    if (string.IsNullOrWhiteSpace(uname)) uname = username.Trim();
                    var err = root.TryGetProperty("error", out var errProp) ? errProp.GetString() ?? "" : "";

                    if (!string.IsNullOrEmpty(uid))
                        onNeedsCode(uid, uname, "");
                    else
                        onError(string.IsNullOrEmpty(err) ? "Kayıt oluşturulamadı." : err);
                }
                else
                {
                    var outStr = raw.Trim('"');
                    if (outStr.StartsWith("OK:"))
                        onNeedsCode(outStr.Substring("OK:".Length).Trim(), username.Trim(), "");
                    else
                        onError(outStr);
                }
            }
            else
            {
                onError($"Kayıt oluşturulamadı ({code})");
            }
        }
        catch (Exception ex)
        {
            onError($"Bağlantı hatası: {ex.Message}");
        }
    }

    public static async void VerifyRegisterCode(string userId, string username, string inputCode, Action<string, string> onVerified, Action<string> onError)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new
            {
                p_user_id = userId.Trim(),
                p_code = inputCode.Trim()
            });

            var (code, body) = await SupabaseClient.PostRequestAsync(
                $"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/verify_prism_code",
                payload
            );

            if (code == 200 && body.Trim() == "true")
                onVerified(userId, username);
            else
                onError("Onay kodu hatalı veya henüz yönetici tarafından onaylanmadı!");
        }
        catch (Exception ex)
        {
            onError($"Bağlantı hatası: {ex.Message}");
        }
    }

    public static async void ResetPasswordWithEngineCode(string email, string engineCode, string newPassword, Action<bool, string> onDone)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new
            {
                p_email = email.Trim(),
                p_engine_code = engineCode.Trim(),
                p_new_password = newPassword.Trim()
            });

            var (code, body) = await SupabaseClient.PostRequestAsync(
                $"{SupabaseClient.SUPABASE_URL}/rest/v1/rpc/reset_prism_password_with_code",
                payload
            );

            if (code == 200)
            {
                var msg = body.Trim().Trim('"');
                if (msg == "OK")
                    onDone(true, "Şifren başarıyla güncellendi! Yeni şifrenle giriş yapabilirsin.");
                else
                    onDone(false, msg);
            }
            else
            {
                onDone(false, $"Sunucu hatası ({code})");
            }
        }
        catch (Exception ex)
        {
            onDone(false, $"Bağlantı hatası: {ex.Message}");
        }
    }
}
