using Varify.Application.Common;
using Varify.Application.DTOs.Profile;

namespace Varify.Application.Abstractions.Services;

public interface IProfileService
{
    Task<Result<ProfileDto>> GetProfileAsync(string userId);

    Task<Result<ProfileDto>> UpdateFavoriteTeamAsync(
        string userId,
        UpdateFavoriteTeamDto request);

    Task<Result<List<MyIncidentDto>>> GetMyIncidentsAsync(string userId);
}
