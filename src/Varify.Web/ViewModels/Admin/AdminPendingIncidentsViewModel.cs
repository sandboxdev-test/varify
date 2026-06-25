using Varify.Web.ViewModels.Shared;

namespace Varify.Web.ViewModels.Admin;

public class AdminPendingIncidentsViewModel
{
    public List<AdminIncidentListItemViewModel> Incidents { get; set; } = [];

    public PaginationViewModel Pagination { get; set; } = new();
}
