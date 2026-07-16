using System.Net.Http.Json;
using System.Text.Json;

namespace Varify.Infrastructure.Integrations.Scout;

public class ScoutApiClient : IScoutApiClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public ScoutApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ScoutApiSearchResponseDto?> SearchAsync(
        string query,
        string mode,
        CancellationToken cancellationToken)
    {
        var requestUri = $"/api/search?query={Uri.EscapeDataString(query)}&mode={Uri.EscapeDataString(mode)}";

        using var response = await _httpClient.GetAsync(requestUri, cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ScoutApiSearchResponseDto>(SerializerOptions, cancellationToken);
    }
}
