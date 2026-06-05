namespace ZinkFutbol.Application.DTOs.Profile;

public class ProfileDto
{
    public string UserId { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int? FavoriteTeamId { get; set; }

    public string? FavoriteTeamName { get; set; }

    public string? FavoriteTeamShortName { get; set; }

    public string? FavoriteTeamLogoUrl { get; set; }

    public List<string> Roles { get; set; } = [];

    public DateTime CreatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }
}