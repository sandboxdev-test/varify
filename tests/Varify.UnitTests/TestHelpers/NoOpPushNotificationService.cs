using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Push;

namespace Varify.UnitTests.TestHelpers;

public class NoOpPushNotificationService : IPushNotificationService
{
    public bool IsConfigured => false;

    public string? PublicKey => null;

    public Task<Result<bool>> SubscribeAsync(string userId, PushSubscribeDto request) =>
        Task.FromResult(Result<bool>.Ok(true));

    public Task<Result<bool>> UnsubscribeAsync(string userId, string endpoint) =>
        Task.FromResult(Result<bool>.Ok(true));

    public Task NotifyUserAsync(string userId, string title, string body, string? url = null) =>
        Task.CompletedTask;
}
