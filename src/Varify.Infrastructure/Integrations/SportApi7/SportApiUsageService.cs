using Microsoft.EntityFrameworkCore;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.FixtureImport;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Integrations.SportApi7;

public class SportApiUsageService : ISportApiUsageService
{
    private readonly VarifyDbContext _context;

    public SportApiUsageService(VarifyDbContext context)
    {
        _context = context;
    }

    public async Task IncrementAsync(CancellationToken cancellationToken)
    {
        var yearMonth = DateTime.UtcNow.ToString("yyyy-MM");

        await _context.Database.ExecuteSqlInterpolatedAsync(
            $@"INSERT INTO ""SportApiUsages"" (""YearMonth"", ""RequestCount"", ""UpdatedAt"")
               VALUES ({yearMonth}, 1, now())
               ON CONFLICT (""YearMonth"") DO UPDATE SET
                 ""RequestCount"" = ""SportApiUsages"".""RequestCount"" + 1,
                 ""UpdatedAt"" = now()",
            cancellationToken);
    }

    public async Task<SportApiUsageDto> GetCurrentUsageAsync(CancellationToken cancellationToken)
    {
        var yearMonth = DateTime.UtcNow.ToString("yyyy-MM");

        var usage = await _context.SportApiUsages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.YearMonth == yearMonth, cancellationToken);

        return new SportApiUsageDto
        {
            YearMonth = yearMonth,
            RequestCount = usage?.RequestCount ?? 0
        };
    }
}
