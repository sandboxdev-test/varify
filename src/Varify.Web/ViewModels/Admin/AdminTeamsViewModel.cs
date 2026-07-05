using Microsoft.AspNetCore.Mvc.Rendering;

namespace Varify.Web.ViewModels.Admin;

public class AdminTeamsViewModel
{
    public List<AdminTeamListItemViewModel> Teams { get; set; } = [];

    public int? LeagueId { get; set; }

    public List<SelectListItem> LeagueOptions { get; set; } = [];
}
