namespace ZinkFutbol.Application.DTOs.Teams;

public class TeamDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string ShortName { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public string? PrimaryColor { get; set; }

    public string? SecondaryColor { get; set; }

    public string Slug { get; set; } = null!;
}