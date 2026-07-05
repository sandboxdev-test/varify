using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Auth;
using Varify.Domain.Constants;
using Varify.Infrastructure.Authentication;
using Varify.Infrastructure.Identity;

namespace Varify.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenGenerator _jwtTokenGenerator;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        JwtTokenGenerator jwtTokenGenerator,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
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

    public async Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is not null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // NOT: E-posta gönderim altyapısı henüz kurulmadı (MVP aşaması).
            // Sıfırlama linki geliştirici loglarına yazılıyor, gerçek bir e-posta gönderilmiyor.
            _logger.LogInformation(
                "Şifre sıfırlama talebi oluşturuldu. Email: {Email}, Link: /auth/reset-password?email={EncodedEmail}&token={EncodedToken}",
                user.Email,
                Uri.EscapeDataString(user.Email!),
                Uri.EscapeDataString(token));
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
