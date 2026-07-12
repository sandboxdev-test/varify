using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Varify.Infrastructure.Persistence;

namespace Varify.IntegrationTests;

public class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    public VarifyDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<VarifyDbContext>()
            .UseNpgsql(_container.GetConnectionString())
            .Options;

        return new VarifyDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}

[CollectionDefinition("Postgres")]
public class PostgresCollection : ICollectionFixture<PostgresFixture>
{
}
