namespace Varify.Infrastructure.Push;

public class VapidOptions
{
    public string PublicKey { get; set; } = null!;

    public string PrivateKey { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(PublicKey) &&
        !string.IsNullOrWhiteSpace(PrivateKey) &&
        !string.IsNullOrWhiteSpace(Subject);
}
