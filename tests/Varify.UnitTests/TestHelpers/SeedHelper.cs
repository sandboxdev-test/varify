using Varify.Domain.Entities;
using Varify.Domain.Enums;
using Varify.Infrastructure.Identity;
using Varify.Infrastructure.Persistence;

namespace Varify.UnitTests.TestHelpers;

public static class SeedHelper
{
    public static async Task CreateUserAsync(VarifyDbContext context, string userId, string displayName)
    {
        context.Users.Add(new ApplicationUser
        {
            Id = userId,
            UserName = $"{userId}@varify.test",
            Email = $"{userId}@varify.test",
            DisplayName = displayName
        });

        await context.SaveChangesAsync();
    }

    public static async Task<MatchIncident> CreateApprovedIncidentAsync(VarifyDbContext context)
    {
        var league = new League { Name = "Süper Lig", Slug = "super-lig" };
        var season = new Season
        {
            League = league,
            Name = "2025/2026",
            StartDate = new DateTime(2025, 8, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            IsActive = true
        };
        var homeTeam = new Team { Name = "Ev Sahibi", ShortName = "EVS", Slug = "ev-sahibi" };
        var awayTeam = new Team { Name = "Deplasman", ShortName = "DEP", Slug = "deplasman" };

        var match = new Match
        {
            Season = season,
            HomeTeam = homeTeam,
            AwayTeam = awayTeam,
            MatchDate = DateTime.UtcNow,
            Status = MatchStatus.Finished
        };

        var incident = new MatchIncident
        {
            Match = match,
            CreatedByUserId = "user-1",
            Minute = 45,
            IncidentType = IncidentType.Penalty,
            Title = "Şüpheli penaltı",
            Description = "Ceza sahası içinde tartışmalı el teması.",
            RefereeDecision = RefereeDecision.PenaltyGiven,
            VarDecision = VarDecision.DecisionConfirmed,
            Status = IncidentStatus.Approved,
            ApprovedAt = DateTime.UtcNow,
            ApprovedByUserId = "admin-1"
        };

        context.MatchIncidents.Add(incident);
        await context.SaveChangesAsync();

        return incident;
    }

    public static async Task<MatchIncident> CreatePendingIncidentAsync(VarifyDbContext context, string createdByUserId)
    {
        var league = new League { Name = "Süper Lig", Slug = "super-lig-pending" };
        var season = new Season
        {
            League = league,
            Name = "2025/2026",
            StartDate = new DateTime(2025, 8, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            IsActive = true
        };
        var homeTeam = new Team { Name = "Ev Sahibi", ShortName = "EVS", Slug = "ev-sahibi-pending" };
        var awayTeam = new Team { Name = "Deplasman", ShortName = "DEP", Slug = "deplasman-pending" };

        var match = new Match
        {
            Season = season,
            HomeTeam = homeTeam,
            AwayTeam = awayTeam,
            MatchDate = DateTime.UtcNow,
            Status = MatchStatus.Finished
        };

        var incident = new MatchIncident
        {
            Match = match,
            CreatedByUserId = createdByUserId,
            Minute = 45,
            IncidentType = IncidentType.Penalty,
            Title = "Şüpheli penaltı",
            Description = "Ceza sahası içinde tartışmalı el teması.",
            RefereeDecision = RefereeDecision.PenaltyGiven,
            VarDecision = VarDecision.DecisionConfirmed,
            Status = IncidentStatus.PendingApproval
        };

        context.MatchIncidents.Add(incident);
        await context.SaveChangesAsync();

        return incident;
    }
}
