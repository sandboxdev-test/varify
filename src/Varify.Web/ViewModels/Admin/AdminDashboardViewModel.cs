namespace Varify.Web.ViewModels.Admin;

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }

    public int TotalTeams { get; set; }

    public int TotalLeagues { get; set; }

    public int TotalSeasons { get; set; }

    public int TotalMatches { get; set; }

    public int TotalIncidents { get; set; }

    public int PendingIncidents { get; set; }

    public int ApprovedIncidents { get; set; }

    public int RejectedIncidents { get; set; }

    public int TotalComments { get; set; }

    public int TotalVotes { get; set; }

    public List<AdminDashboardRecentIncidentViewModel> RecentIncidents { get; set; } = [];

    public List<AdminDashboardRecentMatchViewModel> RecentMatches { get; set; } = [];
}
