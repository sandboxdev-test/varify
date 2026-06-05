namespace ZinkFutbol.Application.DTOs.Leagues;

public class LeagueUpdateDto
{
    public string Name { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public string? Slug { get; set; }
}