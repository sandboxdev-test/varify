namespace Varify.Web.ViewModels.Auth;

public class ResetPasswordViewModel
{
    public string Email { get; set; } = null!;

    public string Token { get; set; } = null!;

    public string NewPassword { get; set; } = null!;
}
