namespace Varify.Infrastructure.FileStorage;

public class FileUploadOptions
{
    public string RootPath { get; set; } = null!;

    public string IncidentImagesPath { get; set; } = "uploads/incidents";

    public string TeamLogosPath { get; set; } = "uploads/teams";

    public string LeagueLogosPath { get; set; } = "uploads/leagues";

    public long MaxImageSizeInBytes { get; set; } = 5 * 1024 * 1024;

    public string[] AllowedImageExtensions { get; set; } =
    [
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    ];

    public string[] AllowedImageContentTypes { get; set; } =
    [
        "image/jpeg",
        "image/png",
        "image/webp"
    ];

    public long MaxVideoSizeInBytes { get; set; } = 100 * 1024 * 1024;

    public string[] AllowedVideoExtensions { get; set; } =
    [
        ".mp4",
        ".mov",
        ".webm"
    ];

    public string[] AllowedVideoContentTypes { get; set; } =
    [
        "video/mp4",
        "video/quicktime",
        "video/webm"
    ];
}
