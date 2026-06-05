using ZinkFutbol.Domain.Common;
using ZinkFutbol.Domain.Enums;

namespace ZinkFutbol.Domain.Entities;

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
}