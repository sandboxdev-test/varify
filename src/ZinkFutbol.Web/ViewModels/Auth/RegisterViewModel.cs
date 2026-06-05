namespace ZinkFutbol.Web.ViewModels.Auth;

public class RegisterViewModel
{
    public string DisplayName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int? FavoriteTeamId { get; set; }
}