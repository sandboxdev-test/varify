using Microsoft.Extensions.Caching.Memory;
using Varify.Application.DTOs.Matches;
using Varify.Domain.Entities;
using Varify.Domain.Enums;
using Varify.Infrastructure.Services;
using Varify.UnitTests.TestHelpers;

namespace Varify.UnitTests.Services;

public class MatchServiceTests
{
    [Fact]
    public async Task GetFilteredAsync_ClampsPageSizeToFifty()
    {
        var context = InMemoryDbContextFactory.Create();
        await SeedHelper.CreateApprovedIncidentAsync(context);

        var sut = new MatchService(context, new MemoryCache(new MemoryCacheOptions()));

        var result = await sut.GetFilteredAsync(new MatchFilterDto { Page = 1, PageSize = 500 });

        Assert.True(result.Success);
        Assert.Equal(50, result.Data!.PageSize);
    }

    [Fact]
    public async Task GetFilteredAsync_ClampsPageNumberToAtLeastOne()
    {
        var context = InMemoryDbContextFactory.Create();
        await SeedHelper.CreateApprovedIncidentAsync(context);

        var sut = new MatchService(context, new MemoryCache(new MemoryCacheOptions()));

        var result = await sut.GetFilteredAsync(new MatchFilterDto { Page = -5, PageSize = 10 });

        Assert.True(result.Success);
        Assert.Equal(1, result.Data!.Page);
    }

    [Fact]
    public async Task GetFilteredAsync_FiltersByTeamId()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);

        var otherHome = new Team { Name = "Başka Ev", ShortName = "BEV", Slug = "baska-ev" };
        var otherAway = new Team { Name = "Başka Deplasman", ShortName = "BDEP", Slug = "baska-deplasman" };
        context.Matches.Add(new Match
        {
            SeasonId = incident.Match.SeasonId,
            HomeTeam = otherHome,
            AwayTeam = otherAway,
            MatchDate = DateTime.UtcNow,
            Status = MatchStatus.Scheduled
        });
        await context.SaveChangesAsync();

        var sut = new MatchService(context, new MemoryCache(new MemoryCacheOptions()));

        var result = await sut.GetFilteredAsync(new MatchFilterDto
        {
            Page = 1,
            PageSize = 10,
            TeamId = incident.Match.HomeTeamId
        });

        Assert.True(result.Success);
        var match = Assert.Single(result.Data!.Items);
        Assert.Equal(incident.MatchId, match.Id);
    }
}
