using System.Net.Http.Json;

namespace GoatLab.Client.Services;

/// <summary>
/// Generic HTTP helper wrapping the typed HttpClient.
/// All feature services delegate to this for consistency.
/// </summary>
public class ApiService
{
    private readonly HttpClient _http;
    public ApiService(HttpClient http) => _http = http;

    public Task<T?> GetAsync<T>(string url) => _http.GetFromJsonAsync<T>(url);

    public async Task<T?> PostAsync<T>(string url, T data)
    {
        var resp = await _http.PostAsJsonAsync(url, data);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<T>();
    }

    public async Task PostAsync<T>(string url, T data, bool noReturn = true)
    {
        var resp = await _http.PostAsJsonAsync(url, data);
        resp.EnsureSuccessStatusCode();
    }

    public async Task PutAsync<T>(string url, T data)
    {
        var resp = await _http.PutAsJsonAsync(url, data);
        resp.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(string url)
    {
        var resp = await _http.DeleteAsync(url);
        resp.EnsureSuccessStatusCode();
    }

    public async Task PatchJsonAsync<T>(string url, T data)
    {
        var req = new HttpRequestMessage(HttpMethod.Patch, url)
        {
            Content = JsonContent.Create(data)
        };
        var resp = await _http.SendAsync(req);
        resp.EnsureSuccessStatusCode();
    }

    public async Task<T?> PostEmptyAsync<T>(string url)
    {
        var resp = await _http.PostAsync(url, null);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<T>();
    }

    public async Task<T?> PostFormAsync<T>(string url, MultipartFormDataContent form)
    {
        var resp = await _http.PostAsync(url, form);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<T>();
    }

    public async Task<byte[]> GetBytesAsync(string url)
    {
        return await _http.GetByteArrayAsync(url);
    }

    public async Task<string> GetStringAsync(string url)
    {
        return await _http.GetStringAsync(url);
    }

    public HttpClient Http => _http;
}
