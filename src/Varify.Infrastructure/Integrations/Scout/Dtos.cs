namespace Varify.Infrastructure.Integrations.Scout;

public sealed class ScoutApiTargetDto
{
    public string Name { get; set; } = null!;

    public string Position { get; set; } = null!;
}

public sealed class ScoutApiPlayerDto
{
    public string Name { get; set; } = null!;

    public string Position { get; set; } = null!;

    public double Score { get; set; }
}

public sealed class ScoutApiSearchResponseDto
{
    public bool Found { get; set; }

    public ScoutApiTargetDto? Target { get; set; }

    public List<ScoutApiPlayerDto> SimilarPlayers { get; set; } = [];
}
