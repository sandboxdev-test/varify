using Microsoft.AspNetCore.Mvc.Rendering;

namespace Varify.Web.ViewModels.Profile;

public class ProfileViewModel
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

    public List<SelectListItem> TeamOptions { get; set; } = [];

    public bool PushNotificationsAvailable { get; set; }
}
