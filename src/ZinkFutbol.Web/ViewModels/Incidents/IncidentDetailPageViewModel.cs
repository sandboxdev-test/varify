namespace ZinkFutbol.Web.ViewModels.Incidents;

public class IncidentDetailPageViewModel
{
    public int Id { get; set; }

    public int MatchId { get; set; }

    public string MatchTitle { get; set; } = null!;

    public string LeagueName { get; set; } = null!;

    public string SeasonName { get; set; } = null!;

    public int Minute { get; set; }

    public int? ExtraMinute { get; set; }

    public string IncidentType { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string RefereeDecision { get; set; } = null!;

    public string VarDecision { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public IncidentVoteSummaryViewModel? VoteSummary { get; set; }

    public List<IncidentMediaViewModel> MediaFiles { get; set; } = [];

    public List<IncidentCommentViewModel> Comments { get; set; } = [];
}