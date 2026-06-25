namespace Varify.Application.DTOs.Matches;

public class MatchFilterDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 15;
    public int? LeagueId { get; set; }
    public int? TeamId { get; set; }
    public string? Search { get; set; }
}
