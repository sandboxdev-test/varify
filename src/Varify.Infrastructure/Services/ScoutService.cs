using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Scout;
using Varify.Infrastructure.Integrations.Scout;

namespace Varify.Infrastructure.Services;

public class ScoutService : IScoutService
{
    private readonly IScoutApiClient _client;
    private readonly ScoutApiOptions _options;

    public ScoutService(IScoutApiClient client, IOptions<ScoutApiOptions> options)
    {
        _client = client;
        _options = options.Value;
    }

    public async Task<Result<ScoutSearchResultDto>> SearchSimilarPlayersAsync(
        string playerName,
        string mode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiBaseUrl))
        {
            return Result<ScoutSearchResultDto>.Fail(
                "Scout servisi yapılandırılmamış. Render ortam değişkenlerinde Scout__ApiBaseUrl değerini ayarlayın.");
        }

        if (string.IsNullOrWhiteSpace(playerName))
        {
            return Result<ScoutSearchResultDto>.Fail("Oyuncu adı girin.");
        }

        var normalizedMode = mode == "all" ? "all" : "merged";

        try
        {
            var response = await _client.SearchAsync(playerName, normalizedMode, cancellationToken);

            if (response is null || !response.Found || response.Target is null)
            {
                return Result<ScoutSearchResultDto>.Fail($"'{playerName}' bulunamadı.");
            }

            var dto = new ScoutSearchResultDto
            {
                TargetName = response.Target.Name,
                TargetPosition = response.Target.Position,
                SimilarPlayers = response.SimilarPlayers
                    .Select(p => new ScoutPlayerDto
                    {
                        Name = p.Name,
                        Position = p.Position,
                        Score = p.Score
                    })
                    .ToList()
            };

            return Result<ScoutSearchResultDto>.Ok(dto);
        }
        catch (HttpRequestException ex)
        {
            return Result<ScoutSearchResultDto>.Fail($"Scout servisine ulaşılamadı: {ex.Message}");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Result<ScoutSearchResultDto>.Fail(
                "Scout servisi çok uzun süredir uyanmıyor. Birkaç dakika sonra tekrar dene.");
        }
    }
}
