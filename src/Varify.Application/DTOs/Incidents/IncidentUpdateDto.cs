using Varify.Domain.Enums;

namespace Varify.Application.DTOs.Incidents;

public class IncidentUpdateDto
{
    public int? Minute { get; set; }

    public int? ExtraMinute { get; set; }

    public IncidentType IncidentType { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public RefereeDecision RefereeDecision { get; set; }

    public VarDecision VarDecision { get; set; }
}
