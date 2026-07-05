namespace Varify.Web.ViewModels.Admin;

public class AdminTeamListItemViewModel
{
    public int Id { get; set; }

    public int? LeagueId { get; set; }

    public string? LeagueName { get; set; }

    public string Name { get; set; } = null!;

    public string ShortName { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public string? PrimaryColor { get; set; }

    public string? SecondaryColor { get; set; }

    public string Slug { get; set; } = null!;
}
