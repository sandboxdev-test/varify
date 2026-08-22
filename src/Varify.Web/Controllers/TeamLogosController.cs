using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Infrastructure.FileStorage;

namespace Varify.Web.Controllers;

public class TeamLogosController : Controller
{
    private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

    private readonly IFileStorageService _fileStorageService;
    private readonly R2Options _r2Options;

    public TeamLogosController(IFileStorageService fileStorageService, IOptions<R2Options> r2Options)
    {
        _fileStorageService = fileStorageService;
        _r2Options = r2Options.Value;
    }

    [HttpGet("/team-logo")]
    public async Task<IActionResult> Get([FromQuery] string? src)
    {
        if (!_r2Options.IsConfigured || string.IsNullOrWhiteSpace(src))
        {
            return NotFound();
        }

        var publicBaseUrl = _r2Options.PublicBaseUrl.TrimEnd('/');

        if (!src.StartsWith(publicBaseUrl, StringComparison.OrdinalIgnoreCase))
        {
            return NotFound();
        }

        var key = src[publicBaseUrl.Length..].TrimStart('/');

        var stream = await _fileStorageService.OpenReadAsync(key);

        if (stream is null)
        {
            return NotFound();
        }

        if (!ContentTypeProvider.TryGetContentType(key, out var contentType))
        {
            contentType = "application/octet-stream";
        }

        Response.Headers.CacheControl = "public, max-age=86400";

        return File(stream, contentType);
    }
}
