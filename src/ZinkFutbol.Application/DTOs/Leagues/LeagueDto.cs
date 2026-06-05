namespace ZinkFutbol.Application.DTOs.Leagues;

public class LeagueDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public string Slug { get; set; } = null!;
}