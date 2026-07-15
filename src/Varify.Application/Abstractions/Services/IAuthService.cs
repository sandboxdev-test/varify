using Varify.Application.Common;
using Varify.Application.DTOs.Auth;

namespace Varify.Application.Abstractions.Services;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(RegisterRequestDto request);

    Task<Result<AuthResponseDto>> LoginAsync(LoginRequestDto request);

    Task<Result<AuthResponseDto>> ExternalLoginAsync(ExternalLoginRequestDto request);

    Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordRequestDto request);

    Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequestDto request);
}
