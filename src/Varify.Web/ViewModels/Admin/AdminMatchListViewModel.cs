namespace Varify.Web.ViewModels.Admin;

public class AdminMatchListViewModel
{
    public List<AdminMatchListItemViewModel> Matches { get; set; } = [];

    public bool IncludeDeleted { get; set; }
}
