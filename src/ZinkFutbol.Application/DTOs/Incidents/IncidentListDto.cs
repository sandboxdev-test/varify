namespace ZinkFutbol.Application.DTOs.Incidents;

public class IncidentListDto
{
    public int Id { get; set; }

    public int MatchId { get; set; }

    public string MatchTitle { get; set; } = null!;

    public int Minute { get; set; }

    public int? ExtraMinute { get; set; }

    public string IncidentType { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string RefereeDecision { get; set; } = null!;

    public string VarDecision { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int CommentCount { get; set; }

    public int VoteCount { get; set; }

    public DateTime CreatedAt { get; set; }
}