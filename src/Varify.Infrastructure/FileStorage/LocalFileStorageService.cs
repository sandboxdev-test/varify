using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Media;

namespace Varify.Infrastructure.FileStorage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly FileUploadOptions _options;

    public LocalFileStorageService(IOptions<FileUploadOptions> options)
    {
        _options = options.Value;
    }

    public Task<Result<FileUploadResultDto>> UploadIncidentImageAsync(
        IFormFile file,
        int incidentId)
    {
        var relativeFolderPath = Path.Combine(
            _options.IncidentImagesPath,
            incidentId.ToString());

        return SaveImageAsync(file, relativeFolderPath);
    }

    public Task<Result<FileUploadResultDto>> UploadTeamLogoAsync(
        IFormFile file,
        int teamId)
    {
        var relativeFolderPath = Path.Combine(
            _options.TeamLogosPath,
            teamId.ToString());

        return SaveImageAsync(file, relativeFolderPath);
    }

    private async Task<Result<FileUploadResultDto>> SaveImageAsync(
        IFormFile file,
        string relativeFolderPath)
    {
        if (file is null || file.Length == 0)
        {
            return Result<FileUploadResultDto>.Fail("Dosya bulunamadı.");
        }

        if (file.Length > _options.MaxImageSizeInBytes)
        {
            return Result<FileUploadResultDto>.Fail("Dosya boyutu en fazla 5 MB olabilir.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!_options.AllowedImageExtensions.Contains(extension))
        {
            return Result<FileUploadResultDto>.Fail("Sadece jpg, jpeg, png ve webp dosyaları yüklenebilir.");
        }

        if (!_options.AllowedImageContentTypes.Contains(file.ContentType))
        {
            return Result<FileUploadResultDto>.Fail("Geçersiz dosya tipi.");
        }

        var safeFileName = $"{Guid.NewGuid():N}{extension}";

        var absoluteFolderPath = Path.Combine(
            _options.RootPath,
            relativeFolderPath);

        Directory.CreateDirectory(absoluteFolderPath);

        var absoluteFilePath = Path.Combine(
            absoluteFolderPath,
            safeFileName);

        await using var stream = new FileStream(absoluteFilePath, FileMode.Create);

        await file.CopyToAsync(stream);

        var fileUrl = "/" + Path.Combine(relativeFolderPath, safeFileName)
            .Replace("\\", "/");

        var result = new FileUploadResultDto
        {
            FileName = safeFileName,
            OriginalFileName = file.FileName,
            FilePath = absoluteFilePath,
            FileUrl = fileUrl,
            ContentType = file.ContentType,
            FileSize = file.Length
        };

        return Result<FileUploadResultDto>.Ok(result, "Dosya yüklendi.");
    }
}
