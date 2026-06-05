using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Auth;

namespace ZinkFutbol.Application.Abstractions.Services;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(RegisterRequestDto request);

    Task<Result<AuthResponseDto>> LoginAsync(LoginRequestDto request);
}