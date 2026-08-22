using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Varify.Application.DTOs.Incidents;
using Varify.Application.DTOs.Votes;
using Varify.Domain.Enums;
using Varify.Infrastructure.FileStorage;
using Varify.Infrastructure.Services;
using Varify.UnitTests.TestHelpers;

namespace Varify.UnitTests.Services;

public class MatchIncidentServiceTests
{
    private static MatchIncidentService CreateSut(Varify.Infrastructure.Persistence.VarifyDbContext context)
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        var auditLogService = new AuditLogService(context);
        var fileUploadOptions = Options.Create(new FileUploadOptions());
        var pushNotificationService = new NoOpPushNotificationService();
        var mediaService = new MediaService(context, null!, fileUploadOptions, cache, auditLogService);
        var commentService = new CommentService(context, auditLogService, pushNotificationService);

        return new MatchIncidentService(context, mediaService, commentService, cache, auditLogService, pushNotificationService);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(131)]
    public async Task CreateAsync_Fails_WhenMinuteIsOutOfRange(int minute)
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        var sut = CreateSut(context);

        var result = await sut.CreateAsync(new IncidentCreateDto
        {
            MatchId = incident.MatchId,
            Minute = minute,
            Title = "Başlık",
            Description = "Açıklama",
            IncidentType = IncidentType.Penalty,
            RefereeDecision = RefereeDecision.PenaltyGiven,
            VarDecision = VarDecision.DecisionConfirmed
        }, "user-1");

        Assert.False(result.Success);
    }

    [Fact]
    public async Task CreateAsync_Fails_WhenMatchDoesNotExist()
    {
        var context = InMemoryDbContextFactory.Create();
        var sut = CreateSut(context);

        var result = await sut.CreateAsync(new IncidentCreateDto
        {
            MatchId = 999,
            Minute = 10,
            Title = "Başlık",
            Description = "Açıklama",
            IncidentType = IncidentType.Penalty,
            RefereeDecision = RefereeDecision.PenaltyGiven,
            VarDecision = VarDecision.DecisionConfirmed
        }, "user-1");

        Assert.False(result.Success);
    }

    [Fact]
    public async Task GetByIdAsync_ComputesVoteSummary_WithoutCallingVoteService()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);

        var voteService = new VoteService(context);
        await voteService.VoteAsync(incident.Id, new VoteCreateDto { VoteType = VoteType.Yes }, "user-a");
        await voteService.VoteAsync(incident.Id, new VoteCreateDto { VoteType = VoteType.Yes }, "user-b");
        await voteService.VoteAsync(incident.Id, new VoteCreateDto { VoteType = VoteType.No }, "user-c");

        var sut = CreateSut(context);

        var result = await sut.GetByIdAsync(incident.Id, "user-c");

        Assert.True(result.Success);
        Assert.Equal(3, result.Data!.VoteSummary!.TotalVotes);
        Assert.Equal(2, result.Data.VoteSummary.YesVotes);
        Assert.Equal(1, result.Data.VoteSummary.NoVotes);
        Assert.Equal(VoteType.No.ToString(), result.Data.VoteSummary.CurrentUserVote);
    }

    [Fact]
    public async Task ApproveAsync_WritesAuditLogEntry()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        incident.Status = IncidentStatus.PendingApproval;
        await context.SaveChangesAsync();

        var sut = CreateSut(context);

        var result = await sut.ApproveAsync(incident.Id, "admin-1");

        Assert.True(result.Success);
        var auditLog = Assert.Single(context.AuditLogs);
        Assert.Equal("IncidentApproved", auditLog.Action);
        Assert.Equal("admin-1", auditLog.ActorUserId);
        Assert.Equal(incident.Id, auditLog.EntityId);
    }

    [Fact]
    public async Task DeleteAsync_HidesIncidentFromReads_AndWritesAuditLog()
    {
        var context = InMemoryDbContextFactory.Create();
        var incident = await SeedHelper.CreateApprovedIncidentAsync(context);
        var sut = CreateSut(context);

        var result = await sut.DeleteAsync(incident.Id, "admin-1");

        Assert.True(result.Success);

        var afterDelete = await sut.GetByIdAsync(incident.Id);
        Assert.False(afterDelete.Success);

        var auditLog = Assert.Single(context.AuditLogs);
        Assert.Equal("IncidentDeleted", auditLog.Action);
        Assert.Equal("admin-1", auditLog.ActorUserId);
        Assert.Equal(incident.Id, auditLog.EntityId);
    }

    [Fact]
    public async Task DeleteAsync_Fails_WhenIncidentDoesNotExist()
    {
        var context = InMemoryDbContextFactory.Create();
        var sut = CreateSut(context);

        var result = await sut.DeleteAsync(999, "admin-1");

        Assert.False(result.Success);
    }
}
