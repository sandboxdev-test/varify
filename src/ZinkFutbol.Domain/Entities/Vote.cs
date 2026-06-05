using ZinkFutbol.Domain.Common;
using ZinkFutbol.Domain.Enums;

namespace ZinkFutbol.Domain.Entities;

public class Vote : AuditableEntity
{
    public int MatchIncidentId { get; set; }

    public MatchIncident MatchIncident { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public VoteType VoteType { get; set; }
}