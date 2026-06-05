using Microsoft.AspNetCore.Http;
using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Media;

namespace ZinkFutbol.Application.Abstractions.Services;

public interface IFileStorageService
{
    Task<Result<FileUploadResultDto>> UploadIncidentImageAsync(
        IFormFile file,
        int incidentId);
}