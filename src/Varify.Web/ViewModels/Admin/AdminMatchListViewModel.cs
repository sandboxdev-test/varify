using Microsoft.AspNetCore.Mvc.Rendering;
using Varify.Web.ViewModels.Shared;

namespace Varify.Web.ViewModels.Admin;

public class AdminMatchListViewModel
{
    public List<AdminMatchListItemViewModel> Matches { get; set; } = [];

    public bool IncludeDeleted { get; set; }

    public int? TeamId { get; set; }

    public string? Search { get; set; }

    public List<SelectListItem> TeamOptions { get; set; } = [];

    public PaginationViewModel Pagination { get; set; } = new();
}
