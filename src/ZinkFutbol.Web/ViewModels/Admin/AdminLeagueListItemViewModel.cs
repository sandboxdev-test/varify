namespace ZinkFutbol.Web.ViewModels.Admin;

public class AdminLeagueListItemViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public string Slug { get; set; } = null!;
}