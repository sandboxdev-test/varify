using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Media;

namespace Varify.Infrastructure.FileStorage;

public class R2FileStorageService : IFileStorageService
{
    private readonly FileUploadOptions _fileOptions;
    private readonly R2Options _r2Options;
    private readonly AmazonS3Client _client;

    public R2FileStorageService(IOptions<FileUploadOptions> fileOptions, IOptions<R2Options> r2Options)
    {
        _fileOptions = fileOptions.Value;
        _r2Options = r2Options.Value;

        var credentials = new BasicAWSCredentials(_r2Options.AccessKeyId, _r2Options.SecretAccessKey);
        var config = new AmazonS3Config
        {
            ServiceURL = $"https://{_r2Options.AccountId}.r2.cloudflarestorage.com",
            ForcePathStyle = true,
            RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
            ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
        };

        _client = new AmazonS3Client(credentials, config);
    }

    public Task<Result<FileUploadResultDto>> UploadIncidentImageAsync(IFormFile file, int incidentId)
    {
        var keyPrefix = $"{_fileOptions.IncidentImagesPath}/{incidentId}";

        return SaveFileAsync(
            file,
            keyPrefix,
            _fileOptions.MaxImageSizeInBytes,
            _fileOptions.AllowedImageExtensions,
            _fileOptions.AllowedImageContentTypes,
            "Dosya boyutu en fazla 5 MB olabilir.",
            "Sadece jpg, jpeg, png ve webp dosyaları yüklenebilir.",
            isImage: true);
    }

    public Task<Result<FileUploadResultDto>> UploadIncidentVideoAsync(IFormFile file, int incidentId)
    {
        var keyPrefix = $"{_fileOptions.IncidentImagesPath}/{incidentId}";

        return SaveFileAsync(
            file,
            keyPrefix,
            _fileOptions.MaxVideoSizeInBytes,
            _fileOptions.AllowedVideoExtensions,
            _fileOptions.AllowedVideoContentTypes,
            "Video boyutu en fazla 100 MB olabilir.",
            "Sadece mp4, mov ve webm dosyaları yüklenebilir.",
            isImage: false);
    }

    public Task<Result<FileUploadResultDto>> UploadTeamLogoAsync(IFormFile file, int teamId)
    {
        var keyPrefix = $"{_fileOptions.TeamLogosPath}/{teamId}";

        return SaveFileAsync(
            file,
            keyPrefix,
            _fileOptions.MaxImageSizeInBytes,
            _fileOptions.AllowedImageExtensions,
            _fileOptions.AllowedImageContentTypes,
            "Dosya boyutu en fazla 5 MB olabilir.",
            "Sadece jpg, jpeg, png ve webp dosyaları yüklenebilir.",
            isImage: true);
    }

    public Task<Result<FileUploadResultDto>> UploadLeagueLogoAsync(IFormFile file, int leagueId)
    {
        var keyPrefix = $"{_fileOptions.LeagueLogosPath}/{leagueId}";

        return SaveFileAsync(
            file,
            keyPrefix,
            _fileOptions.MaxImageSizeInBytes,
            _fileOptions.AllowedImageExtensions,
            _fileOptions.AllowedImageContentTypes,
            "Dosya boyutu en fazla 5 MB olabilir.",
            "Sadece jpg, jpeg, png ve webp dosyaları yüklenebilir.",
            isImage: true);
    }

    private async Task<Result<FileUploadResultDto>> SaveFileAsync(
        IFormFile file,
        string keyPrefix,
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
        var key = $"{keyPrefix}/{safeFileName}";

        Stream uploadStream = file.OpenReadStream();
        var ownsStream = false;

        if (isImage)
        {
            try
            {
                var processedStream = await ImageProcessingHelper.ResizeAndCompressAsync(uploadStream, extension);
                uploadStream.Dispose();
                uploadStream = processedStream;
                ownsStream = true;
            }
            catch (Exception)
            {
                uploadStream = file.OpenReadStream();
            }
        }

        await using var stream = uploadStream;

        var putRequest = new PutObjectRequest
        {
            BucketName = _r2Options.BucketName,
            Key = key,
            InputStream = stream,
            ContentType = file.ContentType,
            AutoCloseStream = false,
            DisablePayloadSigning = true,
            UseChunkEncoding = false
        };

        await _client.PutObjectAsync(putRequest);

        var fileUrl = $"{_r2Options.PublicBaseUrl.TrimEnd('/')}/{key}";

        var result = new FileUploadResultDto
        {
            FileName = safeFileName,
            OriginalFileName = file.FileName,
            FilePath = key,
            FileUrl = fileUrl,
            ContentType = file.ContentType,
            FileSize = ownsStream ? stream.Length : file.Length
        };

        return Result<FileUploadResultDto>.Ok(result, "Dosya yüklendi.");
    }

    public async Task DeleteFileAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        await _client.DeleteObjectAsync(_r2Options.BucketName, filePath);
    }

    public async Task<Stream?> OpenReadAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return null;
        }

        try
        {
            var response = await _client.GetObjectAsync(_r2Options.BucketName, filePath);

            return response.ResponseStream;
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }
}
