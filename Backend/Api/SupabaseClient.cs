using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace PrismPortal.Desktop.Backend.Api;

public static class SupabaseClient
{
    public const string SUPABASE_URL = "https://rphdvzroscxlmmdzureh.supabase.co";
    public const string SUPABASE_ANON_KEY = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InJwaGR2enJvc2N4bG1tZHp1cmVoIiwicm9sZSI6ImFub24iLCJpYXQiOjE3OTcyODI2MDUsImV4cCI6MjExMjg1ODYwNX0.Y9sEIbA32qvBIxKypWFl9jUJOfQmnQ0oGRW4USRG_Ic";
    public const string ADMIN_UID = "8528f9c2-53fa-4c0a-aac9-a04a5289a14b";

    private static readonly HttpClient _http = new();

    public static async Task<(int StatusCode, string Body)> GetRequestAsync(string endpoint, string? bearerToken = null)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, endpoint);
        req.Headers.Add("apikey", SUPABASE_ANON_KEY);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken ?? SUPABASE_ANON_KEY);

        using var res = await _http.SendAsync(req);
        var body = await res.Content.ReadAsStringAsync();
        return ((int)res.StatusCode, body);
    }

    public static async Task<(int StatusCode, string Body)> PostRequestAsync(string endpoint, string jsonBody, string? bearerToken = null, string prefer = "return=minimal")
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, endpoint);
        req.Headers.Add("apikey", SUPABASE_ANON_KEY);
        req.Headers.Add("Prefer", prefer);
        if (!string.IsNullOrEmpty(bearerToken))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

        req.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        using var res = await _http.SendAsync(req);
        var body = await res.Content.ReadAsStringAsync();
        return ((int)res.StatusCode, body);
    }
}
