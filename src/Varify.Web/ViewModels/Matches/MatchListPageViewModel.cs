using Varify.Web.ViewModels.Shared;

namespace Varify.Web.ViewModels.Matches;

public class MatchListPageViewModel
{
    public List<MatchListItemViewModel> Matches { get; set; } = [];

    public PaginationViewModel Pagination { get; set; } = new();

    public string? Search { get; set; }
    public int? LeagueId { get; set; }
    public int? TeamId { get; set; }
    public List<(int Id, string Name)> Leagues { get; set; } = [];
    public List<(int Id, string Name)> Teams { get; set; } = [];
}
