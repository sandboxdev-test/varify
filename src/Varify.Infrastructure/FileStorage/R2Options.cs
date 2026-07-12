namespace Varify.Infrastructure.FileStorage;

public class R2Options
{
    public string AccountId { get; set; } = null!;

    public string AccessKeyId { get; set; } = null!;

    public string SecretAccessKey { get; set; } = null!;

    public string BucketName { get; set; } = null!;

    public string PublicBaseUrl { get; set; } = null!;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(AccountId) &&
        !string.IsNullOrWhiteSpace(AccessKeyId) &&
        !string.IsNullOrWhiteSpace(SecretAccessKey) &&
        !string.IsNullOrWhiteSpace(BucketName) &&
        !string.IsNullOrWhiteSpace(PublicBaseUrl);
}
