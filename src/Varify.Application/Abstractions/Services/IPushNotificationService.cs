using Varify.Application.Common;
using Varify.Application.DTOs.Push;

namespace Varify.Application.Abstractions.Services;

public interface IPushNotificationService
{
    bool IsConfigured { get; }

    string? PublicKey { get; }

    Task<Result<bool>> SubscribeAsync(string userId, PushSubscribeDto request);

    Task<Result<bool>> UnsubscribeAsync(string userId, string endpoint);

    Task NotifyUserAsync(string userId, string title, string body, string? url = null);
}
