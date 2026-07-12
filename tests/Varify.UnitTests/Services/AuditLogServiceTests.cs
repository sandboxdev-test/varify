using Varify.Infrastructure.Services;
using Varify.UnitTests.TestHelpers;

namespace Varify.UnitTests.Services;

public class AuditLogServiceTests
{
    [Fact]
    public async Task LogAsync_PersistsAuditLogEntry()
    {
        var context = InMemoryDbContextFactory.Create();
        var sut = new AuditLogService(context);

        await sut.LogAsync("admin-1", "IncidentRejected", "MatchIncident", 42, "test details");

        var entry = Assert.Single(context.AuditLogs);
        Assert.Equal("admin-1", entry.ActorUserId);
        Assert.Equal("IncidentRejected", entry.Action);
        Assert.Equal("MatchIncident", entry.EntityType);
        Assert.Equal(42, entry.EntityId);
        Assert.Equal("test details", entry.Details);
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsEntriesNewestFirst_WithActorDisplayName()
    {
        var context = InMemoryDbContextFactory.Create();
        var sut = new AuditLogService(context);
        await SeedHelper.CreateUserAsync(context, "admin-1", "Admin Bir");

        await sut.LogAsync("admin-1", "IncidentRejected", "MatchIncident", 1);
        await sut.LogAsync("admin-1", "IncidentDeleted", "MatchIncident", 1);

        var result = await sut.GetPagedAsync(1, 20);

        Assert.True(result.Success);
        Assert.Equal(2, result.Data!.TotalCount);
        Assert.Equal("IncidentDeleted", result.Data.Items[0].Action);
        Assert.Equal("Admin Bir", result.Data.Items[0].ActorDisplayName);
    }
}
