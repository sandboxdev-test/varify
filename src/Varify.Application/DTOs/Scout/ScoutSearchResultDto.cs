namespace Varify.Application.DTOs.Scout;

public class ScoutSearchResultDto
{
    public string TargetName { get; set; } = string.Empty;

    public string TargetPosition { get; set; } = string.Empty;

    public List<ScoutPlayerDto> SimilarPlayers { get; set; } = [];
}
