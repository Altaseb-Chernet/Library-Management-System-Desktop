using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public sealed class LibraryApiClient
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly HttpClient http = new()
    {
        BaseAddress = new Uri(
            Environment.GetEnvironmentVariable("LIBRARY_API_URL")
            ?? "http://localhost:5087/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    public string BaseUrl => http.BaseAddress?.ToString() ?? string.Empty;

    public void SetToken(string token) =>
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    public void ClearToken() =>
        http.DefaultRequestHeaders.Authorization = null;

    public T? GetOrDefault<T>(string url)
    {
        try
        {
            return http.GetFromJsonAsync<T>(url, JsonOpts).GetAwaiter().GetResult();
        }
        catch
        {
            return default;
        }
    }

    public (Result Result, T? Data) PostWithData<T>(string url, object payload)
    {
        try
        {
            var resp = http.PostAsJsonAsync(url, payload, JsonOpts).GetAwaiter().GetResult();
            var body = resp.Content.ReadFromJsonAsync<ApiResult<T>>(JsonOpts).GetAwaiter().GetResult();
            var res = new Result(
                resp.IsSuccessStatusCode && (body?.Ok ?? false),
                body?.Message ?? resp.ReasonPhrase ?? "Request failed.");
            return (res, body is null ? default : body.Data);
        }
        catch (Exception ex)
        {
            return (new Result(false, $"Cannot connect to API ({BaseUrl}): {ex.Message}"), default);
        }
    }

    public Result Send(HttpMethod method, string url, object? payload = null)
    {
        try
        {
            using var req = new HttpRequestMessage(method, url);
            if (payload is not null)
                req.Content = JsonContent.Create(payload, options: JsonOpts);

            using var resp = http.Send(req);
            var body = resp.Content.ReadFromJsonAsync<ApiResult>(JsonOpts).GetAwaiter().GetResult();
            return new Result(
                body?.Ok ?? resp.IsSuccessStatusCode,
                body?.Message ?? resp.ReasonPhrase ?? "Request failed.");
        }
        catch (Exception ex)
        {
            return new Result(false, $"API error: {ex.Message}");
        }
    }

    private sealed record ApiResult(bool Ok, string Message);
    private sealed record ApiResult<T>(bool Ok, string Message, T? Data);
}
