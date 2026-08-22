namespace Varify.Application.DTOs.Push;

public class PushSubscribeDto
{
    public string Endpoint { get; set; } = null!;

    public string P256dh { get; set; } = null!;

    public string Auth { get; set; } = null!;
}
