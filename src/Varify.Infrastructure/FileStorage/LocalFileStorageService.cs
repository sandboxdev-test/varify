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

        return SaveFileAsync(
            file,
            relativeFolderPath,
            _options.MaxImageSizeInBytes,
            _options.AllowedImageExtensions,
            _options.AllowedImageContentTypes,
            "Dosya boyutu en fazla 5 MB olabilir.",
            "Sadece jpg, jpeg, png ve webp dosyaları yüklenebilir.",
            isImage: true);
    }

    public Task<Result<FileUploadResultDto>> UploadIncidentVideoAsync(
        IFormFile file,
        int incidentId)
    {
        var relativeFolderPath = Path.Combine(
            _options.IncidentImagesPath,
            incidentId.ToString());

        return SaveFileAsync(
            file,
            relativeFolderPath,
            _options.MaxVideoSizeInBytes,
            _options.AllowedVideoExtensions,
            _options.AllowedVideoContentTypes,
            "Video boyutu en fazla 100 MB olabilir.",
            "Sadece mp4, mov ve webm dosyaları yüklenebilir.",
            isImage: false);
    }

    public Task<Result<FileUploadResultDto>> UploadTeamLogoAsync(
        IFormFile file,
        int teamId)
    {
        var relativeFolderPath = Path.Combine(
            _options.TeamLogosPath,
            teamId.ToString());

        return SaveFileAsync(
            file,
            relativeFolderPath,
            _options.MaxImageSizeInBytes,
            _options.AllowedImageExtensions,
            _options.AllowedImageContentTypes,
            "Dosya boyutu en fazla 5 MB olabilir.",
            "Sadece jpg, jpeg, png ve webp dosyaları yüklenebilir.",
            isImage: true);
    }

    public Task<Result<FileUploadResultDto>> UploadLeagueLogoAsync(
        IFormFile file,
        int leagueId)
    {
        var relativeFolderPath = Path.Combine(
            _options.LeagueLogosPath,
            leagueId.ToString());

        return SaveFileAsync(
            file,
            relativeFolderPath,
            _options.MaxImageSizeInBytes,
            _options.AllowedImageExtensions,
            _options.AllowedImageContentTypes,
            "Dosya boyutu en fazla 5 MB olabilir.",
            "Sadece jpg, jpeg, png ve webp dosyaları yüklenebilir.",
            isImage: true);
    }

    private async Task<Result<FileUploadResultDto>> SaveFileAsync(
        IFormFile file,
        string relativeFolderPath,
        long maxSizeInBytes,
        string[] allowedExtensions,
        string[] allowedContentTypes,
        string sizeErrorMessage,
        string extensionErrorMessage,
        bool isImage)
    {
        if (file is null || file.Length == 0)
        {
            return Result<FileUploadResultDto>.Fail("Dosya bulunamadı.");
        }

        if (file.Length > maxSizeInBytes)
        {
            return Result<FileUploadResultDto>.Fail(sizeErrorMessage);
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            return Result<FileUploadResultDto>.Fail(extensionErrorMessage);
        }

        if (!allowedContentTypes.Contains(file.ContentType))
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

        long fileSize;

        if (isImage)
        {
            MemoryStream? processedStream = null;

            try
            {
                await using var sourceStream = file.OpenReadStream();
                processedStream = await ImageProcessingHelper.ResizeAndCompressAsync(sourceStream, extension);
            }
            catch (Exception)
            {
                processedStream?.Dispose();
                processedStream = null;
            }

            if (processedStream is not null)
            {
                await using (processedStream)
                await using (var destination = new FileStream(absoluteFilePath, FileMode.Create))
                {
                    await processedStream.CopyToAsync(destination);
                    fileSize = destination.Length;
                }
            }
            else
            {
                await using var stream = new FileStream(absoluteFilePath, FileMode.Create);
                await file.CopyToAsync(stream);
                fileSize = stream.Length;
            }
        }
        else
        {
            await using var stream = new FileStream(absoluteFilePath, FileMode.Create);
            await file.CopyToAsync(stream);
            fileSize = stream.Length;
        }

        var fileUrl = "/" + Path.Combine(relativeFolderPath, safeFileName)
            .Replace("\\", "/");

        var result = new FileUploadResultDto
        {
            FileName = safeFileName,
            OriginalFileName = file.FileName,
            FilePath = absoluteFilePath,
            FileUrl = fileUrl,
            ContentType = file.ContentType,
            FileSize = fileSize
        };

        return Result<FileUploadResultDto>.Ok(result, "Dosya yüklendi.");
    }

    public Task DeleteFileAsync(string filePath)
    {
        if (!string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return Task.CompletedTask;
    }

    public Task<Stream?> OpenReadAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return Task.FromResult<Stream?>(null);
        }

        return Task.FromResult<Stream?>(new FileStream(filePath, FileMode.Open, FileAccess.Read));
    }
}
