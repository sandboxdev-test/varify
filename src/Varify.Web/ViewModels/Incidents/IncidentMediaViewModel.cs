namespace Varify.Web.ViewModels.Incidents;

public class IncidentMediaViewModel
{
    public int Id { get; set; }

    public string FileUrl { get; set; } = null!;

    public string OriginalFileName { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public string MediaType { get; set; } = null!;

    public string Status { get; set; } = null!;
}
