namespace ZinkFutbol.Application.DTOs.Auth;

public class AuthResponseDto
{
    public string UserId { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Token { get; set; } = null!;

    public DateTime TokenExpiresAt { get; set; }

    public List<string> Roles { get; set; } = [];
}