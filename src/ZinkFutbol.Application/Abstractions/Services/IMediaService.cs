using Microsoft.AspNetCore.Http;
using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Media;

namespace ZinkFutbol.Application.Abstractions.Services;

public interface IMediaService
{
    Task<Result<MediaFileDto>> UploadIncidentMediaAsync(
        int incidentId,
        IFormFile file,
        string userId,
        bool isAdminOrModerator);

    Task<Result<List<MediaFileDto>>> GetByIncidentIdAsync(int incidentId);
}