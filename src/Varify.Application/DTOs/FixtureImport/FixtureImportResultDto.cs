namespace Varify.Application.DTOs.FixtureImport;

public class FixtureImportResultDto
{
    public string SeasonName { get; set; } = null!;

    public int TeamsCreated { get; set; }

    public int TeamsUpdated { get; set; }

    public int MatchesCreated { get; set; }

    public int MatchesUpdated { get; set; }
}
