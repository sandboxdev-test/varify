using Microsoft.EntityFrameworkCore;
using Varify.Domain.Entities;
using Varify.Domain.Enums;

namespace Varify.IntegrationTests;

[Collection("Postgres")]
public class TeamMatchRoundTripTests
{
    private readonly PostgresFixture _fixture;

    public TeamMatchRoundTripTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task LeagueSeasonTeamsMatch_RoundTripsThroughRealForeignKeys()
    {
        int matchId;

        await using (var context = _fixture.CreateContext())
        {
            var league = new League
            {
                Name = "Integration Test League",
                Slug = "integration-test-league",
                Country = "Türkiye"
            };
            context.Leagues.Add(league);
            await context.SaveChangesAsync();

            var season = new Season
            {
                LeagueId = league.Id,
                Name = "2099/2100",
                StartDate = new DateTime(2099, 8, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2100, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                IsActive = true
            };
            context.Seasons.Add(season);
            await context.SaveChangesAsync();

            var homeTeam = new Team
            {
                LeagueId = league.Id,
                Name = "Integration Test FC",
                ShortName = "ITF",
                Slug = "integration-test-fc"
            };
            var awayTeam = new Team
            {
                LeagueId = league.Id,
                Name = "Integration Test United",
                ShortName = "ITU",
                Slug = "integration-test-united"
            };
            context.Teams.AddRange(homeTeam, awayTeam);
            await context.SaveChangesAsync();

            var match = new Match
            {
                SeasonId = season.Id,
                HomeTeamId = homeTeam.Id,
                AwayTeamId = awayTeam.Id,
                MatchDate = new DateTime(2099, 9, 1, 18, 0, 0, DateTimeKind.Utc),
                Status = MatchStatus.Scheduled
            };
            context.Matches.Add(match);
            await context.SaveChangesAsync();

            matchId = match.Id;
        }

        await using (var context = _fixture.CreateContext())
        {
            var match = await context.Matches
                .Include(x => x.Season).ThenInclude(x => x.League)
                .Include(x => x.HomeTeam)
                .Include(x => x.AwayTeam)
                .FirstAsync(x => x.Id == matchId);

            Assert.Equal("Integration Test FC", match.HomeTeam.Name);
            Assert.Equal("Integration Test United", match.AwayTeam.Name);
            Assert.Equal("Integration Test League", match.Season.League.Name);
        }
    }
}
