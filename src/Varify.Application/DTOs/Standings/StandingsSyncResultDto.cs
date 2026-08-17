namespace Varify.Application.DTOs.Standings;

public class StandingsSyncResultDto
{
    public string SeasonName { get; set; } = null!;

    public int RowsUpdated { get; set; }

    public DateTime SyncedAt { get; set; }
}
