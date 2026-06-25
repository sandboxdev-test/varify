namespace Varify.Web.ViewModels.Shared;

public class PaginationViewModel
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;

    public Dictionary<string, string?> RouteValues { get; set; } = [];
    public string ActionName { get; set; } = string.Empty;
    public string ControllerName { get; set; } = string.Empty;
}
