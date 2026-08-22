namespace Varify.Web.ViewModels.Stats;

public class StatsPageViewModel
{
    public List<TopIncidentItemViewModel> TopIncidentsByVotes { get; set; } = [];

    public List<TopIncidentItemViewModel> TopIncidentsByComments { get; set; } = [];

    public List<TopContributorItemViewModel> TopContributors { get; set; } = [];

    public int TotalIncidents { get; set; }

    public int TotalVotes { get; set; }

    public int TotalComments { get; set; }
}
