using System.Net.Http.Json;
using System.Text.Json;
using Varify.Application.Abstractions.Services;

namespace Varify.Infrastructure.Integrations.SportApi7;

public class SportApi7Client : ISportApi7Client
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly ISportApiUsageService _usageService;

    public SportApi7Client(HttpClient httpClient, ISportApiUsageService usageService)
    {
        _httpClient = httpClient;
        _usageService = usageService;
    }

    public async Task<List<SofaSeasonDto>> GetSeasonsAsync(int tournamentId, CancellationToken cancellationToken)
    {
        var response = await GetAsync<SofaSeasonsResponseDto>(
            $"/api/v1/unique-tournament/{tournamentId}/seasons",
            cancellationToken);

        return response?.Seasons ?? [];
    }

    public async Task<List<SofaTeamDto>> GetTeamsAsync(int tournamentId, int seasonId, CancellationToken cancellationToken)
    {
        var response = await GetAsync<SofaTeamsResponseDto>(
            $"/api/v1/unique-tournament/{tournamentId}/season/{seasonId}/teams",
            cancellationToken);

        return response?.Teams ?? [];
    }

    public async Task<List<int>> GetRoundNumbersAsync(int tournamentId, int seasonId, CancellationToken cancellationToken)
    {
        var response = await GetAsync<SofaRoundsResponseDto>(
            $"/api/v1/unique-tournament/{tournamentId}/season/{seasonId}/rounds",
            cancellationToken);

        return response?.Rounds.Select(x => x.Round).OrderBy(x => x).ToList() ?? [];
    }

    public async Task<List<SofaEventDto>> GetEventsByRoundAsync(
        int tournamentId,
        int seasonId,
        int round,
        CancellationToken cancellationToken)
    {
        var response = await GetAsync<SofaEventsResponseDto>(
            $"/api/v1/unique-tournament/{tournamentId}/season/{seasonId}/events/round/{round}",
            cancellationToken);

        return response?.Events ?? [];
    }

    public async Task<List<SofaStandingsRowDto>> GetStandingsAsync(int tournamentId, int seasonId, CancellationToken cancellationToken)
    {
        var response = await GetAsync<SofaStandingsResponseDto>(
            $"/api/v1/unique-tournament/{tournamentId}/season/{seasonId}/standings/total",
            cancellationToken);

        if (response is null || response.Standings.Count == 0)
        {
            return [];
        }

        var totalGroup = response.Standings.FirstOrDefault(x =>
            string.Equals(x.Type, "total", StringComparison.OrdinalIgnoreCase));

        return (totalGroup ?? response.Standings[0]).Rows;
    }

    private async Task<T?> GetAsync<T>(string requestUri, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(requestUri, cancellationToken);

        await _usageService.IncrementAsync(cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>(SerializerOptions, cancellationToken);
    }
}
