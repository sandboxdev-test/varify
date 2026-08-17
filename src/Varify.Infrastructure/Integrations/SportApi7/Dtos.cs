namespace Varify.Infrastructure.Integrations.SportApi7;

public sealed class SofaSeasonDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Year { get; set; } = null!;
}

public sealed class SofaSeasonsResponseDto
{
    public List<SofaSeasonDto> Seasons { get; set; } = [];
}

public sealed class SofaTeamColorsDto
{
    public string? Primary { get; set; }

    public string? Secondary { get; set; }
}

public sealed class SofaTeamDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string ShortName { get; set; } = null!;

    public string? NameCode { get; set; }

    public SofaTeamColorsDto? TeamColors { get; set; }
}

public sealed class SofaTeamsResponseDto
{
    public List<SofaTeamDto> Teams { get; set; } = [];
}

public sealed class SofaRoundDto
{
    public int Round { get; set; }
}

public sealed class SofaRoundsResponseDto
{
    public List<SofaRoundDto> Rounds { get; set; } = [];
}

public sealed class SofaRoundInfoDto
{
    public int Round { get; set; }
}

public sealed class SofaStatusDto
{
    public int Code { get; set; }

    public string Type { get; set; } = null!;
}

public sealed class SofaScoreDto
{
    public int? Current { get; set; }
}

public sealed class SofaEventDto
{
    public int Id { get; set; }

    public long StartTimestamp { get; set; }

    public SofaRoundInfoDto? RoundInfo { get; set; }

    public SofaStatusDto Status { get; set; } = null!;

    public SofaTeamDto HomeTeam { get; set; } = null!;

    public SofaTeamDto AwayTeam { get; set; } = null!;

    public SofaScoreDto? HomeScore { get; set; }

    public SofaScoreDto? AwayScore { get; set; }
}

public sealed class SofaEventsResponseDto
{
    public List<SofaEventDto> Events { get; set; } = [];
}

public sealed class SofaStandingsRowDto
{
    public SofaTeamDto Team { get; set; } = null!;

    public int Position { get; set; }

    public int Matches { get; set; }

    public int Wins { get; set; }

    public int Draws { get; set; }

    public int Losses { get; set; }

    public int ScoresFor { get; set; }

    public int ScoresAgainst { get; set; }

    public int Points { get; set; }
}

public sealed class SofaStandingsGroupDto
{
    public string? Type { get; set; }

    public List<SofaStandingsRowDto> Rows { get; set; } = [];
}

public sealed class SofaStandingsResponseDto
{
    public List<SofaStandingsGroupDto> Standings { get; set; } = [];
}
