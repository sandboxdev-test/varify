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

    Task<Result<MediaFileDto>> AddExternalVideoLinkAsync(
        int incidentId,
        string url,
        string userId,
        bool isAdminOrModerator);

    Task<Result<List<MediaFileDto>>> GetByIncidentIdAsync(
        int incidentId,
        string? currentUserId,
        bool isAdminOrModerator);

    Task<Result<PagedResult<MediaFileDto>>> GetPendingPagedAsync(int page, int pageSize);

    Task<Result<MediaFileDto>> ApproveAsync(int mediaFileId, string approvedByUserId);

    Task<Result<MediaFileDto>> RejectAsync(int mediaFileId, string rejectedByUserId);

    Task<Result<bool>> DeleteAsync(int mediaFileId, string deletedByUserId);

    Task<Result<MediaFileStreamDto>> GetFileStreamAsync(
        int mediaFileId,
        string? currentUserId,
        bool isAdminOrModerator);
}
