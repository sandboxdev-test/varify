namespace Varify.Web.ViewModels.Admin;

public class AdminMediaListItemViewModel
{
    public int Id { get; set; }

    public int MatchIncidentId { get; set; }

    public string UploadedByUserId { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public string OriginalFileName { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public string MediaType { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
