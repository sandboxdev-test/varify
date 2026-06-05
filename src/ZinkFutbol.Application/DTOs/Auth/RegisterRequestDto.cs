namespace ZinkFutbol.Application.DTOs.Auth;

public class RegisterRequestDto
{
    public string DisplayName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int? FavoriteTeamId { get; set; }
}