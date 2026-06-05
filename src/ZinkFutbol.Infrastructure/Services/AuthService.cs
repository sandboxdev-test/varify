using Microsoft.AspNetCore.Identity;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Auth;
using ZinkFutbol.Domain.Constants;
using ZinkFutbol.Infrastructure.Authentication;
using ZinkFutbol.Infrastructure.Identity;

namespace ZinkFutbol.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        JwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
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
}