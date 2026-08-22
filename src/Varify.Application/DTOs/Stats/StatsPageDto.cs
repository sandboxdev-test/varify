namespace Varify.Application.DTOs.Stats;

public class StatsPageDto
{
    public List<TopIncidentDto> TopIncidentsByVotes { get; set; } = [];

    public List<TopIncidentDto> TopIncidentsByComments { get; set; } = [];

    public List<TopContributorDto> TopContributors { get; set; } = [];

    public int TotalIncidents { get; set; }

    public int TotalVotes { get; set; }

    public int TotalComments { get; set; }
}
