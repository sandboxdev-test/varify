namespace Varify.Web.ViewModels.Stats;

public class TopIncidentItemViewModel
{
    public int Id { get; set; }

    public int MatchId { get; set; }

    public string MatchTitle { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string IncidentType { get; set; } = null!;

    public int CommentCount { get; set; }

    public int VoteCount { get; set; }
}
