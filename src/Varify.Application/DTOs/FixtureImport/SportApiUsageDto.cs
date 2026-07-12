namespace Varify.Application.DTOs.FixtureImport;

public class SportApiUsageDto
{
    public string YearMonth { get; set; } = null!;

    public int RequestCount { get; set; }

    public int MonthlyLimit { get; set; } = 50;

    public int RemainingRequests => Math.Max(0, MonthlyLimit - RequestCount);
}
