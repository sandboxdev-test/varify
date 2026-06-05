namespace ZinkFutbol.Application.DTOs.Seasons;

public class SeasonUpdateDto
{
    public int LeagueId { get; set; }

    public string Name { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; }
}