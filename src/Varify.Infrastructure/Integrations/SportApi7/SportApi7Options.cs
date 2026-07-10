namespace Varify.Infrastructure.Integrations.SportApi7;

public class SportApi7Options
{
    public string ApiKey { get; set; } = null!;

    public string Host { get; set; } = "sportapi7.p.rapidapi.com";

    public string BaseUrl { get; set; } = "https://sportapi7.p.rapidapi.com";

    public int SuperLigTournamentId { get; set; } = 52;
}
