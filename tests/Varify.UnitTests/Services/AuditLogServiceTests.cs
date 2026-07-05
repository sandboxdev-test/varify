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
}
