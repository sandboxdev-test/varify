namespace ZinkFutbol.Web.ViewModels.Matches;

public class MatchIncidentItemViewModel
{
    public int Id { get; set; }

    public int MatchId { get; set; }

    public int Minute { get; set; }

    public int? ExtraMinute { get; set; }

    public string IncidentType { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string RefereeDecision { get; set; } = null!;

    public string VarDecision { get; set; } = null!;

    public int CommentCount { get; set; }

    public int VoteCount { get; set; }

    public DateTime CreatedAt { get; set; }
}