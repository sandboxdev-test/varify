using Varify.Web.ViewModels.Shared;

namespace Varify.Web.ViewModels.Profile;

public class MyIncidentsViewModel
{
    public List<MyIncidentListItemViewModel> Incidents { get; set; } = [];

    public PaginationViewModel Pagination { get; set; } = new();
}
