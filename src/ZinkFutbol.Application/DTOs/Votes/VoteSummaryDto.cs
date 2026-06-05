namespace ZinkFutbol.Application.DTOs.Votes;

public class VoteSummaryDto
{
    public int IncidentId { get; set; }

    public int TotalVotes { get; set; }

    public int YesVotes { get; set; }

    public int NoVotes { get; set; }

    public double YesPercentage { get; set; }

    public double NoPercentage { get; set; }

    public string? CurrentUserVote { get; set; }
}