using Varify.Application.DTOs.FixtureImport;

namespace Varify.Application.Abstractions.Services;

public interface ISportApiUsageService
{
    Task IncrementAsync(CancellationToken cancellationToken);

    Task<SportApiUsageDto> GetCurrentUsageAsync(CancellationToken cancellationToken);
}
