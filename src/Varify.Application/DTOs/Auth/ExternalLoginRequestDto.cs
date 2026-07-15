namespace Varify.Application.DTOs.Auth;

public class ExternalLoginRequestDto
{
    public string Provider { get; set; } = null!;

    public string ProviderKey { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string DisplayName { get; set; } = null!;
}
