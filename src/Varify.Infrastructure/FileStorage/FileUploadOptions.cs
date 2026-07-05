namespace Varify.Infrastructure.FileStorage;

public class FileUploadOptions
{
    public string RootPath { get; set; } = null!;

    public string IncidentImagesPath { get; set; } = "uploads/incidents";

    public string TeamLogosPath { get; set; } = "uploads/teams";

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
}
