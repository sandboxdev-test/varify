using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Media;
using Varify.Domain.Entities;
using Varify.Domain.Enums;
using Varify.Infrastructure.Caching;
using Varify.Infrastructure.FileStorage;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Services;

public class MediaService : IMediaService
{
    private readonly VarifyDbContext _context;
    private readonly IFileStorageService _fileStorageService;
    private readonly FileUploadOptions _fileUploadOptions;
    private readonly IMemoryCache _cache;
    private readonly IAuditLogService _auditLogService;

    public MediaService(
        VarifyDbContext context,
        IFileStorageService fileStorageService,
        IOptions<FileUploadOptions> fileUploadOptions,
        IMemoryCache cache,
        IAuditLogService auditLogService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
        _fileUploadOptions = fileUploadOptions.Value;
        _cache = cache;
        _auditLogService = auditLogService;
    }

    public async Task<Result<MediaFileDto>> UploadIncidentMediaAsync(
        int incidentId,
        IFormFile file,
        string userId,
        bool isAdminOrModerator)
    {
        var accessCheck = await EnsureCanAddMediaAsync(incidentId, userId, isAdminOrModerator);

        if (!accessCheck.Success || accessCheck.Data is null)
        {
            return Result<MediaFileDto>.Fail(accessCheck.Message, accessCheck.Errors);
        }

        if (file is null)
        {
            return Result<MediaFileDto>.Fail("Dosya bulunamadı.");
        }

        var duplicateExists = await _context.MediaFiles
            .AsNoTracking()
            .AnyAsync(x =>
                x.MatchIncidentId == incidentId &&
                x.OriginalFileName == file.FileName &&
                x.FileSize == file.Length);

        if (duplicateExists)
        {
            return Result<MediaFileDto>.Fail("Bu dosya bu pozisyona zaten eklenmiş.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        MediaType mediaType;
        Result<FileUploadResultDto> uploadResult;

        if (_fileUploadOptions.AllowedImageExtensions.Contains(extension))
        {
            mediaType = MediaType.Image;
            uploadResult = await _fileStorageService.UploadIncidentImageAsync(file, incidentId);
        }
        else if (_fileUploadOptions.AllowedVideoExtensions.Contains(extension))
        {
            mediaType = MediaType.Video;
            uploadResult = await _fileStorageService.UploadIncidentVideoAsync(file, incidentId);
        }
        else
        {
            return Result<MediaFileDto>.Fail("Sadece jpg, jpeg, png, webp, mp4, mov ve webm dosyaları yüklenebilir.");
        }

        if (!uploadResult.Success || uploadResult.Data is null)
        {
            return Result<MediaFileDto>.Fail(
                uploadResult.Message,
                uploadResult.Errors);
        }

        var mediaFile = new MediaFile
        {
            MatchIncidentId = incidentId,
            UploadedByUserId = userId,
            FileName = uploadResult.Data.FileName,
            OriginalFileName = uploadResult.Data.OriginalFileName,
            FilePath = uploadResult.Data.FilePath,
            FileUrl = uploadResult.Data.FileUrl,
            ContentType = uploadResult.Data.ContentType,
            FileSize = uploadResult.Data.FileSize,
            MediaType = mediaType,
            Status = isAdminOrModerator ? MediaStatus.Approved : MediaStatus.Pending,
            ApprovedAt = isAdminOrModerator ? DateTime.UtcNow : null,
            ApprovedByUserId = isAdminOrModerator ? userId : null,
            CreatedAt = DateTime.UtcNow
        };

        await _context.MediaFiles.AddAsync(mediaFile);
        await _context.SaveChangesAsync();

        return Result<MediaFileDto>.Ok(
            MapToDto(mediaFile),
            "Medya dosyası eklendi.");
    }

    public async Task<Result<MediaFileDto>> AddExternalVideoLinkAsync(
        int incidentId,
        string url,
        string userId,
        bool isAdminOrModerator)
    {
        var accessCheck = await EnsureCanAddMediaAsync(incidentId, userId, isAdminOrModerator);

        if (!accessCheck.Success || accessCheck.Data is null)
        {
            return Result<MediaFileDto>.Fail(accessCheck.Message, accessCheck.Errors);
        }

        if (!UrlValidator.IsValidHttpUrl(url))
        {
            return Result<MediaFileDto>.Fail("Geçerli bir video linki gir (http/https).");
        }

        var normalizedUrl = url.Trim();

        var duplicateExists = await _context.MediaFiles
            .AsNoTracking()
            .AnyAsync(x =>
                x.MatchIncidentId == incidentId &&
                x.MediaType == MediaType.ExternalVideoUrl &&
                x.FileUrl == normalizedUrl);

        if (duplicateExists)
        {
            return Result<MediaFileDto>.Fail("Bu video linki bu pozisyona zaten eklenmiş.");
        }

        var host = new Uri(normalizedUrl).Host;

        var mediaFile = new MediaFile
        {
            MatchIncidentId = incidentId,
            UploadedByUserId = userId,
            FileName = "external-link",
            OriginalFileName = host,
            FilePath = normalizedUrl,
            FileUrl = normalizedUrl,
            ContentType = "text/uri-list",
            FileSize = 0,
            MediaType = MediaType.ExternalVideoUrl,
            Status = isAdminOrModerator ? MediaStatus.Approved : MediaStatus.Pending,
            ApprovedAt = isAdminOrModerator ? DateTime.UtcNow : null,
            ApprovedByUserId = isAdminOrModerator ? userId : null,
            CreatedAt = DateTime.UtcNow
        };

        await _context.MediaFiles.AddAsync(mediaFile);
        await _context.SaveChangesAsync();

        return Result<MediaFileDto>.Ok(
            MapToDto(mediaFile),
            "Video linki eklendi.");
    }

    private async Task<Result<MatchIncident>> EnsureCanAddMediaAsync(
        int incidentId,
        string userId,
        bool isAdminOrModerator)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<MatchIncident>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        var incident = await _context.MatchIncidents
            .FirstOrDefaultAsync(x => x.Id == incidentId && !x.IsDeleted);

        if (incident is null)
        {
            return Result<MatchIncident>.Fail("Pozisyon bulunamadı.");
        }

        var isOwner = incident.CreatedByUserId == userId;

        if (!isOwner && !isAdminOrModerator)
        {
            return Result<MatchIncident>.Fail("Bu pozisyona medya ekleme yetkiniz yok.");
        }

        if (!isAdminOrModerator && incident.Status != IncidentStatus.PendingApproval)
        {
            return Result<MatchIncident>.Fail("Kullanıcılar sadece onay bekleyen kendi pozisyonlarına medya ekleyebilir.");
        }

        return Result<MatchIncident>.Ok(incident);
    }

    public async Task<Result<List<MediaFileDto>>> GetByIncidentIdAsync(
        int incidentId,
        string? currentUserId,
        bool isAdminOrModerator)
    {
        var incidentExists = await _context.MatchIncidents
            .AsNoTracking()
            .AnyAsync(x => x.Id == incidentId && !x.IsDeleted);

        if (!incidentExists)
        {
            return Result<List<MediaFileDto>>.Fail("Pozisyon bulunamadı.");
        }

        var hasCurrentUser = !string.IsNullOrWhiteSpace(currentUserId);

        var mediaFiles = await _context.MediaFiles
            .AsNoTracking()
            .Where(x => x.MatchIncidentId == incidentId)
            .Where(x =>
                isAdminOrModerator ||
                x.Status == MediaStatus.Approved ||
                (hasCurrentUser && x.UploadedByUserId == currentUserId))
            .OrderBy(x => x.CreatedAt)
            .Select(x => new MediaFileDto
            {
                Id = x.Id,
                MatchIncidentId = x.MatchIncidentId,
                UploadedByUserId = x.UploadedByUserId,
                FileName = x.FileName,
                OriginalFileName = x.OriginalFileName,
                FileUrl = x.MediaType == MediaType.ExternalVideoUrl ? x.FileUrl : "/media/" + x.Id,
                ContentType = x.ContentType,
                FileSize = x.FileSize,
                MediaType = x.MediaType.ToString(),
                Status = x.Status.ToString(),
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Result<List<MediaFileDto>>.Ok(mediaFiles);
    }

    public async Task<Result<PagedResult<MediaFileDto>>> GetPendingPagedAsync(int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _context.MediaFiles
            .AsNoTracking()
            .Where(x => x.Status == MediaStatus.Pending);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new MediaFileDto
            {
                Id = x.Id,
                MatchIncidentId = x.MatchIncidentId,
                UploadedByUserId = x.UploadedByUserId,
                FileName = x.FileName,
                OriginalFileName = x.OriginalFileName,
                FileUrl = x.MediaType == MediaType.ExternalVideoUrl ? x.FileUrl : "/media/" + x.Id,
                ContentType = x.ContentType,
                FileSize = x.FileSize,
                MediaType = x.MediaType.ToString(),
                Status = x.Status.ToString(),
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Result<PagedResult<MediaFileDto>>.Ok(new PagedResult<MediaFileDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<Result<MediaFileDto>> ApproveAsync(int mediaFileId, string approvedByUserId)
    {
        if (string.IsNullOrWhiteSpace(approvedByUserId))
        {
            return Result<MediaFileDto>.Fail("Onaylayan kullanıcı bilgisi bulunamadı.");
        }

        var mediaFile = await _context.MediaFiles
            .FirstOrDefaultAsync(x => x.Id == mediaFileId);

        if (mediaFile is null)
        {
            return Result<MediaFileDto>.Fail("Medya bulunamadı.");
        }

        if (mediaFile.Status == MediaStatus.Approved)
        {
            return Result<MediaFileDto>.Fail("Medya zaten onaylanmış.");
        }

        mediaFile.Status = MediaStatus.Approved;
        mediaFile.ApprovedAt = DateTime.UtcNow;
        mediaFile.ApprovedByUserId = approvedByUserId;
        mediaFile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        await _auditLogService.LogAsync(
            approvedByUserId,
            "MediaApproved",
            nameof(MediaFile),
            mediaFile.Id);

        return Result<MediaFileDto>.Ok(MapToDto(mediaFile), "Medya onaylandı.");
    }

    public async Task<Result<MediaFileDto>> RejectAsync(int mediaFileId, string rejectedByUserId)
    {
        if (string.IsNullOrWhiteSpace(rejectedByUserId))
        {
            return Result<MediaFileDto>.Fail("Reddeden kullanıcı bilgisi bulunamadı.");
        }

        var mediaFile = await _context.MediaFiles
            .FirstOrDefaultAsync(x => x.Id == mediaFileId);

        if (mediaFile is null)
        {
            return Result<MediaFileDto>.Fail("Medya bulunamadı.");
        }

        if (mediaFile.Status == MediaStatus.Rejected)
        {
            return Result<MediaFileDto>.Fail("Medya zaten reddedilmiş.");
        }

        mediaFile.Status = MediaStatus.Rejected;
        mediaFile.ApprovedAt = null;
        mediaFile.ApprovedByUserId = null;
        mediaFile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        await _auditLogService.LogAsync(
            rejectedByUserId,
            "MediaRejected",
            nameof(MediaFile),
            mediaFile.Id);

        return Result<MediaFileDto>.Ok(MapToDto(mediaFile), "Medya reddedildi.");
    }

    public async Task<Result<bool>> DeleteAsync(int mediaFileId, string deletedByUserId)
    {
        if (string.IsNullOrWhiteSpace(deletedByUserId))
        {
            return Result<bool>.Fail("Silen kullanıcı bilgisi bulunamadı.");
        }

        var mediaFile = await _context.MediaFiles
            .FirstOrDefaultAsync(x => x.Id == mediaFileId);

        if (mediaFile is null)
        {
            return Result<bool>.Fail("Medya bulunamadı.");
        }

        if (mediaFile.MediaType != MediaType.ExternalVideoUrl)
        {
            await _fileStorageService.DeleteFileAsync(mediaFile.FilePath);
        }

        _context.MediaFiles.Remove(mediaFile);
        await _context.SaveChangesAsync();

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        await _auditLogService.LogAsync(
            deletedByUserId,
            "MediaDeleted",
            nameof(MediaFile),
            mediaFileId);

        return Result<bool>.Ok(true, "Medya kalıcı olarak silindi.");
    }

    private static MediaFileDto MapToDto(MediaFile mediaFile)
    {
        return new MediaFileDto
        {
            Id = mediaFile.Id,
            MatchIncidentId = mediaFile.MatchIncidentId,
            UploadedByUserId = mediaFile.UploadedByUserId,
            FileName = mediaFile.FileName,
            OriginalFileName = mediaFile.OriginalFileName,
            FileUrl = mediaFile.MediaType == MediaType.ExternalVideoUrl
                ? mediaFile.FileUrl
                : $"/media/{mediaFile.Id}",
            ContentType = mediaFile.ContentType,
            FileSize = mediaFile.FileSize,
            MediaType = mediaFile.MediaType.ToString(),
            Status = mediaFile.Status.ToString(),
            CreatedAt = mediaFile.CreatedAt
        };
    }

    public async Task<Result<MediaFileStreamDto>> GetFileStreamAsync(
        int mediaFileId,
        string? currentUserId,
        bool isAdminOrModerator)
    {
        var mediaFile = await _context.MediaFiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == mediaFileId);

        if (mediaFile is null || mediaFile.MediaType == MediaType.ExternalVideoUrl)
        {
            return Result<MediaFileStreamDto>.Fail("Medya bulunamadı.");
        }

        var isOwner = !string.IsNullOrWhiteSpace(currentUserId) && mediaFile.UploadedByUserId == currentUserId;
        var canView = isAdminOrModerator || isOwner || mediaFile.Status == MediaStatus.Approved;

        if (!canView)
        {
            return Result<MediaFileStreamDto>.Fail("Bu medyayı görüntüleme yetkiniz yok.");
        }

        var stream = await _fileStorageService.OpenReadAsync(mediaFile.FilePath);

        if (stream is null)
        {
            return Result<MediaFileStreamDto>.Fail("Medya dosyası bulunamadı.");
        }

        return Result<MediaFileStreamDto>.Ok(new MediaFileStreamDto
        {
            Stream = stream,
            ContentType = mediaFile.ContentType,
            FileName = mediaFile.OriginalFileName
        });
    }
}
