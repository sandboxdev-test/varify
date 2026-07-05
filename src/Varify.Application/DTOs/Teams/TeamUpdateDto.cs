namespace Varify.Application.DTOs.Teams;

public class TeamUpdateDto
{
    public int? LeagueId { get; set; }

    public string Name { get; set; } = null!;

    public string ShortName { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public string? PrimaryColor { get; set; }

    public string? SecondaryColor { get; set; }
}
