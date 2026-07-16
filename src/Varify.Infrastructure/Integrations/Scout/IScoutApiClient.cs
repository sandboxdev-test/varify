namespace Varify.Infrastructure.Integrations.Scout;

public interface IScoutApiClient
{
    Task<ScoutApiSearchResponseDto?> SearchAsync(string query, string mode, CancellationToken cancellationToken);
}
