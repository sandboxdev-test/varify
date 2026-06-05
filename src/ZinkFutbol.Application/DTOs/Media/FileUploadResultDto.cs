namespace ZinkFutbol.Application.DTOs.Media;

public class FileUploadResultDto
{
    public string FileName { get; set; } = null!;

    public string OriginalFileName { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long FileSize { get; set; }
}