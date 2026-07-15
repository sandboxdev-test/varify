using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Auth;
using Varify.Infrastructure.Authentication;
using Varify.Infrastructure.Identity;
using Varify.Web.ViewModels.Auth;

namespace Varify.Web.Controllers;

public class AuthController : Controller
{
    private const string AuthCookieName = "VARIFY_AUTH_TOKEN";
    private const string LegacyAuthCookieName = "ZINK_AUTH_TOKEN";

    private readonly IAuthService _authService;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly GoogleAuthOptions _googleAuthOptions;

    public AuthController(
        IAuthService authService,
        SignInManager<ApplicationUser> signInManager,
        IOptions<GoogleAuthOptions> googleAuthOptions)
    {
        _authService = authService;
        _signInManager = signInManager;
        _googleAuthOptions = googleAuthOptions.Value;
    }

    [HttpGet("/auth/register")]
    public IActionResult Register()
    {
        ViewBag.GoogleLoginEnabled = _googleAuthOptions.IsConfigured;
        return View(new RegisterViewModel());
    }

    [HttpPost("/auth/register")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register([FromForm] RegisterViewModel model)
    {
        ViewBag.GoogleLoginEnabled = _googleAuthOptions.IsConfigured;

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
        ViewBag.GoogleLoginEnabled = _googleAuthOptions.IsConfigured;
        return View(new LoginViewModel());
    }

    [HttpPost("/auth/login")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login([FromForm] LoginViewModel model)
    {
        ViewBag.GoogleLoginEnabled = _googleAuthOptions.IsConfigured;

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

    [HttpGet("/auth/google-login")]
    public IActionResult GoogleLogin()
    {
        if (!_googleAuthOptions.IsConfigured)
        {
            TempData["ErrorMessage"] = "Google ile giriş şu anda kullanılamıyor.";
            return RedirectToAction(nameof(Login));
        }

        var redirectUrl = Url.Action(nameof(GoogleCallback), "Auth");
        var properties = _signInManager.ConfigureExternalAuthenticationProperties(
            GoogleDefaults.AuthenticationScheme,
            redirectUrl);

        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet("/auth/google-callback")]
    public async Task<IActionResult> GoogleCallback(string? remoteError = null)
    {
        if (remoteError is not null)
        {
            TempData["ErrorMessage"] = "Google ile giriş iptal edildi veya başarısız oldu.";
            return RedirectToAction(nameof(Login));
        }

        var info = await _signInManager.GetExternalLoginInfoAsync();

        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

        if (info is null)
        {
            TempData["ErrorMessage"] = "Google hesabı bilgileri alınamadı.";
            return RedirectToAction(nameof(Login));
        }

        var email = info.Principal.FindFirstValue(ClaimTypes.Email);

        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["ErrorMessage"] = "Google hesabından email bilgisi alınamadı.";
            return RedirectToAction(nameof(Login));
        }

        var displayName = info.Principal.FindFirstValue(ClaimTypes.Name) ?? email;

        var result = await _authService.ExternalLoginAsync(new ExternalLoginRequestDto
        {
            Provider = info.LoginProvider,
            ProviderKey = info.ProviderKey,
            Email = email,
            DisplayName = displayName
        });

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Login));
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
