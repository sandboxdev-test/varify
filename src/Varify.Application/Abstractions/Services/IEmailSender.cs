namespace Varify.Application.Abstractions.Services;

public interface IEmailSender
{
    Task<bool> SendAsync(
        string toEmail,
        string subject,
        string htmlBody,
        string? plainTextBody,
        CancellationToken cancellationToken);
}
