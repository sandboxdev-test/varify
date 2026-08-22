using Microsoft.AspNetCore.Http;
using Varify.Application.Common;
using Varify.Application.DTOs.Media;

namespace Varify.Application.Abstractions.Services;

public interface IFileStorageService
{
    Task<Result<FileUploadResultDto>> UploadIncidentImageAsync(
        IFormFile file,
        int incidentId);

    Task<Result<FileUploadResultDto>> UploadIncidentVideoAsync(
        IFormFile file,
        int incidentId);

    Task<Result<FileUploadResultDto>> UploadTeamLogoAsync(
        IFormFile file,
        int teamId);

    Task<Result<FileUploadResultDto>> UploadLeagueLogoAsync(
        IFormFile file,
        int leagueId);

    Task DeleteFileAsync(string filePath);

    Task<Stream?> OpenReadAsync(string filePath);
}
