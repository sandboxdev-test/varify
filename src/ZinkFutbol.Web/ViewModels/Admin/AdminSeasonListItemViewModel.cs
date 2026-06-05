namespace ZinkFutbol.Web.ViewModels.Admin;

public class AdminSeasonListItemViewModel
{
    public int Id { get; set; }

    public int LeagueId { get; set; }

    public string LeagueName { get; set; } = null!;

    public string Name { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; }
}