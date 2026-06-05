using Varify.Application.Common;
using Varify.Application.DTOs.Auth;

namespace Varify.Application.Abstractions.Services;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(RegisterRequestDto request);

    Task<Result<AuthResponseDto>> LoginAsync(LoginRequestDto request);
}
