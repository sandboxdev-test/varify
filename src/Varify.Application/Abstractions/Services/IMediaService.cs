using Microsoft.AspNetCore.Http;
using Varify.Application.Common;
using Varify.Application.DTOs.Media;

namespace Varify.Application.Abstractions.Services;

public interface IMediaService
{
    Task<Result<MediaFileDto>> UploadIncidentMediaAsync(
        int incidentId,
        IFormFile file,
        string userId,
        bool isAdminOrModerator);

    Task<Result<List<MediaFileDto>>> GetByIncidentIdAsync(int incidentId);
}
