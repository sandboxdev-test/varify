namespace Varify.Web.ViewModels.Admin;

public class AdminDashboardRecentIncidentViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string MatchTitle { get; set; } = null!;

    public int? Minute { get; set; }

    public int? ExtraMinute { get; set; }

    public string IncidentType { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
