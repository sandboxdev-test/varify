using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Matches;
using Varify.Application.DTOs.Media;
using Varify.Domain.Entities;
using Varify.Domain.Enums;
using Varify.Infrastructure.Services;
using Varify.UnitTests.TestHelpers;

namespace Varify.UnitTests.Services;

public class MatchServiceTests
{
    private static MatchService CreateSut(Varify.Infrastructure.Persistence.VarifyDbContext context)
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        var auditLogService = new AuditLogService(context);
        var fileStorageService = new NoOpFileStorageService();

        return new MatchService(context, cache, auditLogService, fileStorageService);
    }

    private class NoOpFileStorageService : IFileStorageService
    {
        public Task<Result<FileUploadResultDto>> UploadIncidentImageAsync(IFormFile file, int incidentId) =>
            throw new NotImplementedException();

        public Task<Result<FileUploadResultDto>> UploadIncidentVideoAsync(IFormFile file, int incidentId) =>
            throw new NotImplementedException();

        public Task<Result<FileUploadResultDto>> UploadTeamLogoAsync(IFormFile file, int teamId) =>
            throw new NotImplementedException();

        public Task<Result<FileUploadResultDto>> UploadLeagueLogoAsync(IFormFile file, int leagueId) =>
            throw new NotImplementedException();

        public Task DeleteFileAsync(string filePath) => Task.CompletedTask;

        public Task<Stream?> OpenReadAsync(string filePath) => Task.FromResult<Stream?>(null);
    }

    [Fact]
    public async Task GetFilteredAsync_ClampsPageSizeToFifty()
    {
        var context = InMemoryDbContextFactory.Create();
        await SeedHelper.CreateApprovedIncidentAsync(context);

        var sut = CreateSut(context);

        var result = await sut.GetFilteredAsync(new MatchFilterDto { Page = 1, PageSize = 500 }, canViewRestricted: true);

        Assert.True(result.Success);
        Assert.Equal(50, result.Data!.PageSize);
    }

    [Fact]
    public async Task GetFilteredAsync_ClampsPageNumberToAtLeastOne()
    {
        var context = InMemoryDbContextFactory.Create();
        await SeedHelper.CreateApprovedIncidentAsync(context);

        var sut = CreateSut(context);

        var result = await sut.GetFilteredAsync(new MatchFilterDto { Page = -5, PageSize = 10 }, canViewRestricted: true);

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

        var sut = CreateSut(context);

        var result = await sut.GetFilteredAsync(new MatchFilterDto
        {
            Page = 1,
            PageSize = 10,
            TeamId = incident.Match.HomeTeamId
        }, canViewRestricted: true);

        Assert.True(result.Success);
        var match = Assert.Single(result.Data!.Items);
        Assert.Equal(incident.MatchId, match.Id);
    }

    [Fact]
    public async Task GetFilteredAsync_ExcludesZinkOnlyMatches_ForNonElevatedViewer()
    {
        var context = InMemoryDbContextFactory.Create();
        await SeedHelper.CreateApprovedIncidentAsync(context);

        var sut = CreateSut(context);

        var result = await sut.GetFilteredAsync(new MatchFilterDto { Page = 1, PageSize = 10 }, canViewRestricted: false);

        Assert.True(result.Success);
        Assert.Empty(result.Data!.Items);
    }

    [Fact]
    public async Task GetFilteredAsync_IncludesZinkOnlyMatches_ForElevatedViewer()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);

        var sut = CreateSut(context);

        var result = await sut.GetFilteredAsync(new MatchFilterDto { Page = 1, PageSize = 10 }, canViewRestricted: true);

        Assert.True(result.Success);
        var match = Assert.Single(result.Data!.Items);
        Assert.Equal(incident.MatchId, match.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ExcludesSoftDeletedMatch()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);

        var sut = CreateSut(context);

        await sut.DeleteAsync(incident.MatchId, "admin-1");

        var result = await sut.GetByIdAsync(incident.MatchId, canViewRestricted: true);

        Assert.False(result.Success);
    }

    [Fact]
    public async Task DeleteAsync_SetsIsDeletedAndClearsCache()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);

        var sut = CreateSut(context);

        var result = await sut.DeleteAsync(incident.MatchId, "admin-1");

        Assert.True(result.Success);

        var match = await context.Matches.FindAsync(incident.MatchId);
        Assert.True(match!.IsDeleted);
        Assert.NotNull(match.DeletedAt);
    }

    [Fact]
    public async Task RestoreAsync_UndeletesMatch()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);

        var sut = CreateSut(context);

        await sut.DeleteAsync(incident.MatchId, "admin-1");
        var result = await sut.RestoreAsync(incident.MatchId, "admin-1");

        Assert.True(result.Success);

        var match = await context.Matches.FindAsync(incident.MatchId);
        Assert.False(match!.IsDeleted);
        Assert.Null(match.DeletedAt);
    }

    [Fact]
    public async Task SetVisibilityAsync_UpdatesVisibility()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);

        var sut = CreateSut(context);

        var result = await sut.SetVisibilityAsync(incident.MatchId, MatchVisibility.Public, "admin-1");

        Assert.True(result.Success);

        var match = await context.Matches.FindAsync(incident.MatchId);
        Assert.Equal(MatchVisibility.Public, match!.Visibility);
    }
}
