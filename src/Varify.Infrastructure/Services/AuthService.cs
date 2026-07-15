using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Auth;
using Varify.Domain.Constants;
using Varify.Infrastructure.Authentication;
using Varify.Infrastructure.Email;
using Varify.Infrastructure.Identity;

namespace Varify.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenGenerator _jwtTokenGenerator;
    private readonly IEmailSender _emailSender;
    private readonly SmtpOptions _smtpOptions;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        JwtTokenGenerator jwtTokenGenerator,
        IEmailSender emailSender,
        IOptions<SmtpOptions> smtpOptions,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _emailSender = emailSender;
        _smtpOptions = smtpOptions.Value;
        _logger = logger;
    }

    public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterRequestDto request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser is not null)
        {
            return Result<AuthResponseDto>.Fail("Bu email adresi zaten kullanılıyor.");
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            DisplayName = request.DisplayName,
            FavoriteTeamId = request.FavoriteTeamId,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);

        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors
                .Select(x => x.Description)
                .ToList();

            return Result<AuthResponseDto>.Fail("Kullanıcı oluşturulamadı.", errors);
        }

        await _userManager.AddToRoleAsync(user, RoleNames.User);

        var roles = await _userManager.GetRolesAsync(user);

        var token = _jwtTokenGenerator.GenerateToken(user, roles, out var expiresAt);

        var response = new AuthResponseDto
        {
            UserId = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email!,
            Token = token,
            TokenExpiresAt = expiresAt,
            Roles = roles.ToList()
        };

        return Result<AuthResponseDto>.Ok(response, "Kayıt başarılı.");
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(LoginRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            return Result<AuthResponseDto>.Fail("Email veya şifre hatalı.");
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return Result<AuthResponseDto>.Fail("Hesabınız engellenmiştir.");
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);

        if (!passwordValid)
        {
            return Result<AuthResponseDto>.Fail("Email veya şifre hatalı.");
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);

        var token = _jwtTokenGenerator.GenerateToken(user, roles, out var expiresAt);

        var response = new AuthResponseDto
        {
            UserId = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email!,
            Token = token,
            TokenExpiresAt = expiresAt,
            Roles = roles.ToList()
        };

        return Result<AuthResponseDto>.Ok(response, "Giriş başarılı.");
    }

    public async Task<Result<AuthResponseDto>> ExternalLoginAsync(ExternalLoginRequestDto request)
    {
        var user = await _userManager.FindByLoginAsync(request.Provider, request.ProviderKey);

        if (user is null)
        {
            user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = request.Email,
                    Email = request.Email,
                    DisplayName = request.DisplayName,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await _userManager.CreateAsync(user);

                if (!createResult.Succeeded)
                {
                    var errors = createResult.Errors
                        .Select(x => x.Description)
                        .ToList();

                    return Result<AuthResponseDto>.Fail("Kullanıcı oluşturulamadı.", errors);
                }

                await _userManager.AddToRoleAsync(user, RoleNames.User);
            }

            var addLoginResult = await _userManager.AddLoginAsync(
                user,
                new UserLoginInfo(request.Provider, request.ProviderKey, request.Provider));

            if (!addLoginResult.Succeeded)
            {
                var errors = addLoginResult.Errors
                    .Select(x => x.Description)
                    .ToList();

                return Result<AuthResponseDto>.Fail("Google hesabı bağlanamadı.", errors);
            }
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return Result<AuthResponseDto>.Fail("Hesabınız engellenmiştir.");
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);

        var token = _jwtTokenGenerator.GenerateToken(user, roles, out var expiresAt);

        var response = new AuthResponseDto
        {
            UserId = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email!,
            Token = token,
            TokenExpiresAt = expiresAt,
            Roles = roles.ToList()
        };

        return Result<AuthResponseDto>.Ok(response, "Giriş başarılı.");
    }

    public async Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is not null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var link =
                $"{_smtpOptions.PublicBaseUrl}/auth/reset-password?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(token)}";

            var htmlBody =
                $"<p>Merhaba,</p>" +
                $"<p>Varify hesabın için bir şifre sıfırlama talebi aldık. Şifreni sıfırlamak için aşağıdaki linke tıkla:</p>" +
                $"<p><a href=\"{link}\">{link}</a></p>" +
                $"<p>Bu talebi sen oluşturmadıysan bu e-postayı yok sayabilirsin.</p>";

            var plainTextBody =
                $"Varify hesabın için şifre sıfırlama talebi aldık. Şifreni sıfırlamak için: {link}\n\n" +
                "Bu talebi sen oluşturmadıysan bu e-postayı yok sayabilirsin.";

            var sent = await _emailSender.SendAsync(
                user.Email!,
                "Varify - Şifre Sıfırlama",
                htmlBody,
                plainTextBody,
                CancellationToken.None);

            if (!sent)
            {
                _logger.LogWarning(
                    "Şifre sıfırlama e-postası gönderilemedi. Email: {Email}, Link: {Link}",
                    user.Email,
                    link);
            }
        }

        return Result<bool>.Ok(true, "Bu email adresine ait bir hesap varsa, şifre sıfırlama linki oluşturuldu.");
    }

    public async Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            return Result<bool>.Fail("Şifre sıfırlanamadı.");
        }

        var resetResult = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);

        if (!resetResult.Succeeded)
        {
            var errors = resetResult.Errors
                .Select(x => x.Description)
                .ToList();

            return Result<bool>.Fail("Şifre sıfırlanamadı.", errors);
        }

        return Result<bool>.Ok(true, "Şifren başarıyla güncellendi.");
    }
}
