using Microsoft.EntityFrameworkCore;
using ZinkFutbol.Domain.Entities;
using ZinkFutbol.Infrastructure.Persistence;

namespace ZinkFutbol.Infrastructure.Seed;

public static class FootballDataSeeder
{
    public static async Task SeedAsync(ZinkFutbolDbContext context)
    {
        await SeedLeaguesAsync(context);
        await SeedTeamsAsync(context);
        await SeedSeasonsAsync(context);
    }

    private static async Task SeedLeaguesAsync(ZinkFutbolDbContext context)
    {
        if (await context.Leagues.AnyAsync())
        {
            return;
        }

        var leagues = new List<League>
        {
            new()
            {
                Name = "Trendyol Süper Lig",
                Country = "Türkiye",
                Slug = "trendyol-super-lig"
            },
            new()
            {
                Name = "Trendyol 1. Lig",
                Country = "Türkiye",
                Slug = "trendyol-1-lig"
            }
        };

        await context.Leagues.AddRangeAsync(leagues);
        await context.SaveChangesAsync();
    }

    private static async Task SeedTeamsAsync(ZinkFutbolDbContext context)
    {
        if (await context.Teams.AnyAsync())
        {
            return;
        }

        var teams = new List<Team>
        {
            new()
            {
                Name = "Galatasaray",
                ShortName = "GS",
                Slug = "galatasaray",
                PrimaryColor = "#FDB912",
                SecondaryColor = "#A90432"
            },
            new()
            {
                Name = "Fenerbahçe",
                ShortName = "FB",
                Slug = "fenerbahce",
                PrimaryColor = "#002D72",
                SecondaryColor = "#FFED00"
            },
            new()
            {
                Name = "Beşiktaş",
                ShortName = "BJK",
                Slug = "besiktas",
                PrimaryColor = "#000000",
                SecondaryColor = "#FFFFFF"
            },
            new()
            {
                Name = "Trabzonspor",
                ShortName = "TS",
                Slug = "trabzonspor",
                PrimaryColor = "#7A263A",
                SecondaryColor = "#0099D8"
            },
            new()
            {
                Name = "Başakşehir",
                ShortName = "IBFK",
                Slug = "basaksehir",
                PrimaryColor = "#F58220",
                SecondaryColor = "#002F6C"
            },
            new()
            {
                Name = "Kasımpaşa",
                ShortName = "KAS",
                Slug = "kasimpasa",
                PrimaryColor = "#005BAC",
                SecondaryColor = "#FFFFFF"
            }
        };

        await context.Teams.AddRangeAsync(teams);
        await context.SaveChangesAsync();
    }

    private static async Task SeedSeasonsAsync(ZinkFutbolDbContext context)
    {
        if (await context.Seasons.AnyAsync())
        {
            return;
        }

        var superLig = await context.Leagues
            .FirstAsync(x => x.Slug == "trendyol-super-lig");

        var season = new Season
        {
            LeagueId = superLig.Id,
            Name = "2025/2026",
            StartDate = new DateTime(2025, 8, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            IsActive = true
        };

        await context.Seasons.AddAsync(season);
        await context.SaveChangesAsync();
    }
}