using Microsoft.Extensions.Options;
using Varify.Infrastructure.Integrations.Scout;
using Varify.Infrastructure.Services;

namespace Varify.UnitTests.Services;

public class ScoutServiceTests
{
    private class FakeScoutApiClient : IScoutApiClient
    {
        public ScoutApiSearchResponseDto? Response { get; set; }

        public Exception? ThrowOnSearch { get; set; }

        public Task<ScoutApiSearchResponseDto?> SearchAsync(string query, string mode, CancellationToken cancellationToken)
        {
            if (ThrowOnSearch is not null)
            {
                throw ThrowOnSearch;
            }

            return Task.FromResult(Response);
        }
    }

    private static ScoutService CreateSut(FakeScoutApiClient client, string baseUrl = "http://localhost:9001")
    {
        var options = Options.Create(new ScoutApiOptions { ApiBaseUrl = baseUrl });

        return new ScoutService(client, options);
    }

    [Fact]
    public async Task SearchSimilarPlayersAsync_ReturnsMappedResult_WhenFound()
    {
        var client = new FakeScoutApiClient
        {
            Response = new ScoutApiSearchResponseDto
            {
                Found = true,
                Target = new ScoutApiTargetDto { Name = "Mauro Icardi", Position = "Centre-Forward" },
                SimilarPlayers =
                [
                    new ScoutApiPlayerDto { Name = "Player A", Position = "Centre-Forward", Score = 91.2 }
                ]
            }
        };

        var sut = CreateSut(client);

        var result = await sut.SearchSimilarPlayersAsync("Icardi", "merged", CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal("Mauro Icardi", result.Data!.TargetName);
        Assert.Single(result.Data.SimilarPlayers);
        Assert.Equal(91.2, result.Data.SimilarPlayers[0].Score);
    }

    [Fact]
    public async Task SearchSimilarPlayersAsync_Fails_WhenPlayerNotFound()
    {
        var client = new FakeScoutApiClient
        {
            Response = new ScoutApiSearchResponseDto { Found = false }
        };

        var sut = CreateSut(client);

        var result = await sut.SearchSimilarPlayersAsync("Bilinmeyen Oyuncu", "merged", CancellationToken.None);

        Assert.False(result.Success);
        Assert.Contains("bulunamadı", result.Message);
    }

    [Fact]
    public async Task SearchSimilarPlayersAsync_Fails_WhenBaseUrlNotConfigured()
    {
        var client = new FakeScoutApiClient();
        var sut = CreateSut(client, baseUrl: "");

        var result = await sut.SearchSimilarPlayersAsync("Icardi", "merged", CancellationToken.None);

        Assert.False(result.Success);
        Assert.Contains("yapılandırılmamış", result.Message);
    }

    [Fact]
    public async Task SearchSimilarPlayersAsync_Fails_WhenApiThrowsHttpRequestException()
    {
        var client = new FakeScoutApiClient
        {
            ThrowOnSearch = new HttpRequestException("connection refused")
        };

        var sut = CreateSut(client);

        var result = await sut.SearchSimilarPlayersAsync("Icardi", "merged", CancellationToken.None);

        Assert.False(result.Success);
        Assert.Contains("ulaşılamadı", result.Message);
    }
}
