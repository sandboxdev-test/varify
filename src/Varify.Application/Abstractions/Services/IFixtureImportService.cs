using Varify.Application.Common;
using Varify.Application.DTOs.FixtureImport;

namespace Varify.Application.Abstractions.Services;

public interface IFixtureImportService
{
    Task<Result<FixtureImportResultDto>> ImportSuperLigFixtureAsync(CancellationToken cancellationToken);
}
