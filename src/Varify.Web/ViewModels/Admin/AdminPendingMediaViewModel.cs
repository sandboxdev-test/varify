using Varify.Web.ViewModels.Shared;

namespace Varify.Web.ViewModels.Admin;

public class AdminPendingMediaViewModel
{
    public List<AdminMediaListItemViewModel> MediaFiles { get; set; } = [];

    public PaginationViewModel Pagination { get; set; } = new();
}
