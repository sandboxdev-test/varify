using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Auth;
using Varify.Web.ViewModels.Auth;

namespace Varify.Web.Controllers;

public class AuthController : Controller
{
    private const string AuthCookieName = "VARIFY_AUTH_TOKEN";
    private const string LegacyAuthCookieName = "ZINK_AUTH_TOKEN";

    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet("/auth/register")]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost("/auth/register")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register([FromForm] RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.RegisterAsync(new RegisterRequestDto
        {
            DisplayName = model.DisplayName,
            Email = model.Email,
            Password = model.Password,
            FavoriteTeamId = model.FavoriteTeamId
        });

        if (!result.Success || result.Data is null)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            return View(model);
        }

        SetAuthCookie(result.Data.Token, result.Data.TokenExpiresAt);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet("/auth/login")]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost("/auth/login")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login([FromForm] LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.LoginAsync(new LoginRequestDto
        {
            Email = model.Email,
            Password = model.Password
        });

        if (!result.Success || result.Data is null)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            return View(model);
        }

        SetAuthCookie(result.Data.Token, result.Data.TokenExpiresAt);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost("/auth/logout")]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(AuthCookieName);
        Response.Cookies.Delete(LegacyAuthCookieName);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet("/auth/forgot-password")]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [HttpPost("/auth/forgot-password")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ForgotPassword([FromForm] ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.ForgotPasswordAsync(new ForgotPasswordRequestDto
        {
            Email = model.Email
        });

        TempData["SuccessMessage"] = result.Message;

        return RedirectToAction(nameof(Login));
    }

    [HttpGet("/auth/reset-password")]
    public IActionResult ResetPassword([FromQuery] string? email, [FromQuery] string? token)
    {
        return View(new ResetPasswordViewModel
        {
            Email = email ?? string.Empty,
            Token = token ?? string.Empty
        });
    }

    [HttpPost("/auth/reset-password")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResetPassword([FromForm] ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.ResetPasswordAsync(new ResetPasswordRequestDto
        {
            Email = model.Email,
            Token = model.Token,
            NewPassword = model.NewPassword
        });

        if (!result.Success)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = result.Message;

        return RedirectToAction(nameof(Login));
    }

    private void SetAuthCookie(string token, DateTime expiresAt)
    {
        Response.Cookies.Delete(LegacyAuthCookieName);

        Response.Cookies.Append(
            AuthCookieName,
            token,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = expiresAt
            });
    }

    private void AddErrorsToModelState(List<string> errors, string fallbackMessage)
    {
        if (errors.Any())
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return;
        }

        ModelState.AddModelError(string.Empty, fallbackMessage);
    }
}
