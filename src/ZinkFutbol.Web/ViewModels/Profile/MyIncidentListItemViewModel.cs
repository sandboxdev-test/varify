namespace ZinkFutbol.Web.ViewModels.Profile;

public class MyIncidentListItemViewModel
{
    public int Id { get; set; }

    public int MatchId { get; set; }

    public string MatchTitle { get; set; } = null!;

    public int Minute { get; set; }

    public int? ExtraMinute { get; set; }

    public string IncidentType { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int CommentCount { get; set; }

    public int VoteCount { get; set; }

    public DateTime CreatedAt { get; set; }
}