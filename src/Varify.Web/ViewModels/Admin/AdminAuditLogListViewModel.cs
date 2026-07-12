using Varify.Web.ViewModels.Shared;

namespace Varify.Web.ViewModels.Admin;

public class AdminAuditLogListViewModel
{
    public List<AdminAuditLogItemViewModel> Logs { get; set; } = [];

    public PaginationViewModel Pagination { get; set; } = new();
}
