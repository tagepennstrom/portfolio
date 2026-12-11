using System.Net.Http.Json;
using Portfolio.Models;

namespace Portfolio.Services;

/// <summary>Loads site content from wwwroot/data/profile.json once and caches it.</summary>
public class ProfileService(HttpClient http)
{
    private Task<Profile>? _profile;

    public Task<Profile> GetAsync() => _profile ??= LoadAsync();

    private async Task<Profile> LoadAsync() =>
        await http.GetFromJsonAsync<Profile>("data/profile.json")
        ?? throw new InvalidOperationException("data/profile.json is empty.");
}
