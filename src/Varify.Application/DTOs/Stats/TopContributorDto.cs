namespace Varify.Application.DTOs.Stats;

public class TopContributorDto
{
    public string UserId { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public int ApprovedIncidentCount { get; set; }
}
