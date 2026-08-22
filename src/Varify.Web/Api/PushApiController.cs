using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Push;

namespace Varify.Web.Api;

[ApiController]
public class PushApiController : ControllerBase
{
    private readonly IPushNotificationService _pushNotificationService;

    public PushApiController(IPushNotificationService pushNotificationService)
    {
        _pushNotificationService = pushNotificationService;
    }

    [HttpGet("api/push/public-key")]
    public IActionResult GetPublicKey()
    {
        if (!_pushNotificationService.IsConfigured)
        {
            return NotFound();
        }

        return Ok(new { publicKey = _pushNotificationService.PublicKey });
    }

    [Authorize]
    [HttpPost("api/push/subscribe")]
    public async Task<IActionResult> Subscribe(PushSubscribeDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _pushNotificationService.SubscribeAsync(userId, request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [Authorize]
    [HttpPost("api/push/unsubscribe")]
    public async Task<IActionResult> Unsubscribe([FromBody] PushUnsubscribeRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _pushNotificationService.UnsubscribeAsync(userId, request.Endpoint);

        return Ok(result);
    }
}

public class PushUnsubscribeRequest
{
    public string Endpoint { get; set; } = null!;
}
