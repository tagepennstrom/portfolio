using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using Portfolio.Models;

namespace Portfolio.Services;

/// <summary>Loads site content from wwwroot/data/profile.json once and caches it.</summary>
public class ProfileService(HttpClient http)
{
    private Task<Profile>? _profile;

    public Task<Profile> GetAsync() => _profile ??= LoadAsync();

    private async Task<Profile> LoadAsync()
    {
        // Revalidate with the server on every visit, so the browser never serves a stale
        // or broken cached copy (for example one fetched mid-deploy).
        var request = new HttpRequestMessage(HttpMethod.Get, "data/profile.json");
        request.SetBrowserRequestCache(BrowserRequestCache.NoCache);

        using var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Profile>()
            ?? throw new InvalidOperationException("data/profile.json is empty.");
    }
}
