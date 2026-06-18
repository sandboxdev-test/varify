namespace Varify.Application.DTOs.Admin;

public class AdminDashboardDto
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

    public List<RecentIncidentDto> RecentIncidents { get; set; } = [];

    public List<RecentMatchDto> RecentMatches { get; set; } = [];
}
