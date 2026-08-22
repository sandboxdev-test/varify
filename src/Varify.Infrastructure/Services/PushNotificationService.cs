using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Push;
using Varify.Domain.Entities;
using Varify.Infrastructure.Persistence;
using Varify.Infrastructure.Push;
using WebPush;

namespace Varify.Infrastructure.Services;

public class PushNotificationService : IPushNotificationService
{
    private readonly VarifyDbContext _context;
    private readonly VapidOptions _vapidOptions;
    private readonly ILogger<PushNotificationService> _logger;

    public PushNotificationService(
        VarifyDbContext context,
        IOptions<VapidOptions> vapidOptions,
        ILogger<PushNotificationService> logger)
    {
        _context = context;
        _vapidOptions = vapidOptions.Value;
        _logger = logger;
    }

    public bool IsConfigured => _vapidOptions.IsConfigured;

    public string? PublicKey => _vapidOptions.IsConfigured ? _vapidOptions.PublicKey : null;

    public async Task<Result<bool>> SubscribeAsync(string userId, PushSubscribeDto request)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<bool>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        if (string.IsNullOrWhiteSpace(request.Endpoint) ||
            string.IsNullOrWhiteSpace(request.P256dh) ||
            string.IsNullOrWhiteSpace(request.Auth))
        {
            return Result<bool>.Fail("Geçersiz abonelik bilgisi.");
        }

        var existing = await _context.PushSubscriptions
            .FirstOrDefaultAsync(x => x.Endpoint == request.Endpoint);

        if (existing is not null)
        {
            existing.UserId = userId;
            existing.P256dh = request.P256dh;
            existing.Auth = request.Auth;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            await _context.PushSubscriptions.AddAsync(new Domain.Entities.PushSubscription
            {
                UserId = userId,
                Endpoint = request.Endpoint,
                P256dh = request.P256dh,
                Auth = request.Auth,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();

        return Result<bool>.Ok(true, "Bildirimler açıldı.");
    }

    public async Task<Result<bool>> UnsubscribeAsync(string userId, string endpoint)
    {
        var subscription = await _context.PushSubscriptions
            .FirstOrDefaultAsync(x => x.UserId == userId && x.Endpoint == endpoint);

        if (subscription is null)
        {
            return Result<bool>.Ok(true, "Bildirim aboneliği zaten yok.");
        }

        _context.PushSubscriptions.Remove(subscription);
        await _context.SaveChangesAsync();

        return Result<bool>.Ok(true, "Bildirimler kapatıldı.");
    }

    public async Task NotifyUserAsync(string userId, string title, string body, string? url = null)
    {
        if (!_vapidOptions.IsConfigured || string.IsNullOrWhiteSpace(userId))
        {
            return;
        }

        var subscriptions = await _context.PushSubscriptions
            .Where(x => x.UserId == userId)
            .ToListAsync();

        if (subscriptions.Count == 0)
        {
            return;
        }

        var vapidDetails = new VapidDetails(_vapidOptions.Subject, _vapidOptions.PublicKey, _vapidOptions.PrivateKey);
        var client = new WebPushClient();

        var payload = JsonSerializer.Serialize(new { title, body, url });

        foreach (var subscription in subscriptions)
        {
            var pushSubscription = new WebPush.PushSubscription(
                subscription.Endpoint,
                subscription.P256dh,
                subscription.Auth);

            try
            {
                await client.SendNotificationAsync(pushSubscription, payload, vapidDetails);
            }
            catch (WebPushException exception) when (
                exception.StatusCode == System.Net.HttpStatusCode.NotFound ||
                exception.StatusCode == System.Net.HttpStatusCode.Gone)
            {
                _context.PushSubscriptions.Remove(subscription);
            }
            catch (WebPushException exception)
            {
                _logger.LogWarning(exception, "Push notification failed for subscription {SubscriptionId}", subscription.Id);
            }
        }

        await _context.SaveChangesAsync();
    }
}
