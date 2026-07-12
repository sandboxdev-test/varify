using Microsoft.EntityFrameworkCore;
using Npgsql;
using Varify.Domain.Entities;

namespace Varify.IntegrationTests;

[Collection("Postgres")]
public class SportApiUsageTests
{
    private readonly PostgresFixture _fixture;

    public SportApiUsageTests(PostgresFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task DuplicateYearMonth_ViolatesUniqueConstraint()
    {
        await using var context = _fixture.CreateContext();

        context.SportApiUsages.Add(new SportApiUsage
        {
            YearMonth = "9999-01",
            RequestCount = 1,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        context.SportApiUsages.Add(new SportApiUsage
        {
            YearMonth = "9999-01",
            RequestCount = 1,
            UpdatedAt = DateTime.UtcNow
        });

        var exception = await Record.ExceptionAsync(() => context.SaveChangesAsync());

        Assert.NotNull(exception);
        Assert.IsType<DbUpdateException>(exception);
        Assert.IsType<PostgresException>(exception.InnerException);
    }

    [Fact]
    public async Task UpsertOnConflict_IncrementsRequestCount()
    {
        await using var context = _fixture.CreateContext();
        const string yearMonth = "9999-02";

        for (var i = 0; i < 2; i++)
        {
            await context.Database.ExecuteSqlInterpolatedAsync(
                $@"INSERT INTO ""SportApiUsages"" (""YearMonth"", ""RequestCount"", ""UpdatedAt"")
                   VALUES ({yearMonth}, 1, now())
                   ON CONFLICT (""YearMonth"") DO UPDATE SET
                     ""RequestCount"" = ""SportApiUsages"".""RequestCount"" + 1,
                     ""UpdatedAt"" = now()");
        }

        var usage = await context.SportApiUsages
            .AsNoTracking()
            .FirstAsync(x => x.YearMonth == yearMonth);

        Assert.Equal(2, usage.RequestCount);
    }
}
