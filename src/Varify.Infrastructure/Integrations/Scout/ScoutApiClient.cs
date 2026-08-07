using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Varify.Infrastructure.Integrations.Scout;

public class ScoutApiClient : IScoutApiClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromSeconds(3),
        TimeSpan.FromSeconds(5),
        TimeSpan.FromSeconds(8),
        TimeSpan.FromSeconds(13),
        TimeSpan.FromSeconds(20),
        TimeSpan.FromSeconds(30)
    ];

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

        for (var attempt = 0; ; attempt++)
        {
            try
            {
                using var response = await _httpClient.GetAsync(requestUri, cancellationToken);

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<ScoutApiSearchResponseDto>(SerializerOptions, cancellationToken);
            }
            catch (HttpRequestException ex) when (attempt < RetryDelays.Length && IsTransient(ex.StatusCode))
            {
                await Task.Delay(RetryDelays[attempt], cancellationToken);
            }
        }
    }

    private static bool IsTransient(HttpStatusCode? statusCode)
    {
        return statusCode is null
            or HttpStatusCode.BadGateway
            or HttpStatusCode.ServiceUnavailable
            or HttpStatusCode.GatewayTimeout
            or HttpStatusCode.TooManyRequests;
    }
}
