using ZinkFutbol.Domain.Enums;

namespace ZinkFutbol.Application.DTOs.Incidents;

public class IncidentCreateDto
{
    public int MatchId { get; set; }

    public int Minute { get; set; }

    public int? ExtraMinute { get; set; }

    public IncidentType IncidentType { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public RefereeDecision RefereeDecision { get; set; }

    public VarDecision VarDecision { get; set; }
}