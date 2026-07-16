using Varify.Application.DTOs.Scout;

namespace Varify.Web.ViewModels.Scout;

public class ScoutIndexViewModel
{
    public string? PlayerNameQuery { get; set; }

    public string Mode { get; set; } = "merged";

    public string? TargetName { get; set; }

    public string? TargetPosition { get; set; }

    public List<ScoutPlayerDto> SimilarPlayers { get; set; } = [];

    public string? ErrorMessage { get; set; }
}
