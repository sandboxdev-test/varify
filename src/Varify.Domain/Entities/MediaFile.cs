using Varify.Domain.Common;
using Varify.Domain.Enums;

namespace Varify.Domain.Entities;

public class MediaFile : AuditableEntity
{
    public int MatchIncidentId { get; set; }

    public MatchIncident MatchIncident { get; set; } = null!;

    public string UploadedByUserId { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public string OriginalFileName { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long FileSize { get; set; }

    public MediaType MediaType { get; set; }

    public MediaStatus Status { get; set; } = MediaStatus.Pending;

    public DateTime? ApprovedAt { get; set; }

    public string? ApprovedByUserId { get; set; }
}
