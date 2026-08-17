using Microsoft.AspNetCore.Mvc.Rendering;

namespace Varify.Web.ViewModels.Admin;

public class AdminMatchListViewModel
{
    public List<AdminMatchListItemViewModel> Matches { get; set; } = [];

    public bool IncludeDeleted { get; set; }

    public int? TeamId { get; set; }

    public List<SelectListItem> TeamOptions { get; set; } = [];
}
