namespace Varify.Infrastructure.Integrations.SportApi7;

public interface ISportApi7Client
{
    Task<List<SofaSeasonDto>> GetSeasonsAsync(int tournamentId, CancellationToken cancellationToken);

    Task<List<SofaTeamDto>> GetTeamsAsync(int tournamentId, int seasonId, CancellationToken cancellationToken);

    Task<List<int>> GetRoundNumbersAsync(int tournamentId, int seasonId, CancellationToken cancellationToken);

    Task<List<SofaEventDto>> GetEventsByRoundAsync(
        int tournamentId,
        int seasonId,
        int round,
        CancellationToken cancellationToken);

    Task<List<SofaStandingsRowDto>> GetStandingsAsync(
        int tournamentId,
        int seasonId,
        CancellationToken cancellationToken);
}
