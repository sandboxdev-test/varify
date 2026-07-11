using Varify.Web.ViewModels.Shared;

namespace Varify.Web.ViewModels.Admin;

public class AdminUserListViewModel
{
    public List<AdminUserListItemViewModel> Users { get; set; } = [];

    public PaginationViewModel Pagination { get; set; } = new();
}
