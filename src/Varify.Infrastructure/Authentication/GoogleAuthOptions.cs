namespace Varify.Infrastructure.Authentication;

public class GoogleAuthOptions
{
    public string ClientId { get; set; } = null!;

    public string ClientSecret { get; set; } = null!;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ClientId) &&
        !string.IsNullOrWhiteSpace(ClientSecret);
}
