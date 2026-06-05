using ZinkFutbol.Domain.Common;
using ZinkFutbol.Domain.Enums;

namespace ZinkFutbol.Domain.Entities;

public class MatchIncident : SoftDeleteEntity
{
    public int MatchId { get; set; }

    public Match Match { get; set; } = null!;

    public string CreatedByUserId { get; set; } = null!;

    public int Minute { get; set; }

    public int? ExtraMinute { get; set; }

    public IncidentType IncidentType { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public RefereeDecision RefereeDecision { get; set; }

    public VarDecision VarDecision { get; set; }

    public IncidentStatus Status { get; set; } = IncidentStatus.PendingApproval;

    public DateTime? ApprovedAt { get; set; }

    public string? ApprovedByUserId { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public ICollection<Vote> Votes { get; set; } = new List<Vote>();

    public ICollection<MediaFile> MediaFiles { get; set; } = new List<MediaFile>();
}