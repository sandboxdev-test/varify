using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Media;
using ZinkFutbol.Domain.Entities;
using ZinkFutbol.Domain.Enums;
using ZinkFutbol.Infrastructure.Persistence;

namespace ZinkFutbol.Infrastructure.Services;

public class MediaService : IMediaService
{
    private readonly ZinkFutbolDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public MediaService(
        ZinkFutbolDbContext context,
        IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task<Result<MediaFileDto>> UploadIncidentMediaAsync(
        int incidentId,
        IFormFile file,
        string userId,
        bool isAdminOrModerator)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<MediaFileDto>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        var incident = await _context.MatchIncidents
            .FirstOrDefaultAsync(x => x.Id == incidentId && !x.IsDeleted);

        if (incident is null)
        {
            return Result<MediaFileDto>.Fail("Pozisyon bulunamadı.");
        }

        var isOwner = incident.CreatedByUserId == userId;

        if (!isOwner && !isAdminOrModerator)
        {
            return Result<MediaFileDto>.Fail("Bu pozisyona medya ekleme yetkiniz yok.");
        }

        if (!isAdminOrModerator && incident.Status != IncidentStatus.PendingApproval)
        {
            return Result<MediaFileDto>.Fail("Kullanıcılar sadece onay bekleyen kendi pozisyonlarına medya ekleyebilir.");
        }

        var uploadResult = await _fileStorageService.UploadIncidentImageAsync(file, incidentId);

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
            MediaType = MediaType.Image,
            CreatedAt = DateTime.UtcNow
        };

        await _context.MediaFiles.AddAsync(mediaFile);
        await _context.SaveChangesAsync();

        return Result<MediaFileDto>.Ok(
            MapToDto(mediaFile),
            "Medya dosyası eklendi.");
    }

    public async Task<Result<List<MediaFileDto>>> GetByIncidentIdAsync(int incidentId)
    {
        var incidentExists = await _context.MatchIncidents
            .AsNoTracking()
            .AnyAsync(x => x.Id == incidentId && !x.IsDeleted);

        if (!incidentExists)
        {
            return Result<List<MediaFileDto>>.Fail("Pozisyon bulunamadı.");
        }

        var mediaFiles = await _context.MediaFiles
            .AsNoTracking()
            .Where(x => x.MatchIncidentId == incidentId)
            .OrderBy(x => x.CreatedAt)
            .Select(x => new MediaFileDto
            {
                Id = x.Id,
                MatchIncidentId = x.MatchIncidentId,
                UploadedByUserId = x.UploadedByUserId,
                FileName = x.FileName,
                OriginalFileName = x.OriginalFileName,
                FileUrl = x.FileUrl,
                ContentType = x.ContentType,
                FileSize = x.FileSize,
                MediaType = x.MediaType.ToString(),
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Result<List<MediaFileDto>>.Ok(mediaFiles);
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
            FileUrl = mediaFile.FileUrl,
            ContentType = mediaFile.ContentType,
            FileSize = mediaFile.FileSize,
            MediaType = mediaFile.MediaType.ToString(),
            CreatedAt = mediaFile.CreatedAt
        };
    }
}