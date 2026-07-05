using Microsoft.EntityFrameworkCore;
using Varify.Infrastructure.Persistence;

namespace Varify.UnitTests.TestHelpers;

public static class InMemoryDbContextFactory
{
    public static VarifyDbContext Create()
    {
        var options = new DbContextOptionsBuilder<VarifyDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new VarifyDbContext(options);
    }
}
