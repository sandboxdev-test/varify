namespace Varify.Application.DTOs.Media;

public class MediaFileStreamDto
{
    public Stream Stream { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public string FileName { get; set; } = null!;
}
