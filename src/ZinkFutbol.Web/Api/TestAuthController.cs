using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ZinkFutbol.Web.Api;

[ApiController]
[Route("api/test-auth")]
public class TestAuthController : ControllerBase
{
    [HttpGet("public")]
    public IActionResult Public()
    {
        return Ok("Bu endpoint herkese açık.");
    }

    [Authorize]
    [HttpGet("protected")]
    public IActionResult Protected()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var displayName = User.FindFirstValue("displayName");

        return Ok(new
        {
            Message = "JWT doğrulandı. Bu endpoint korumalı.",
            UserId = userId,
            DisplayName = displayName
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin-only")]
    public IActionResult AdminOnly()
    {
        return Ok("Bu endpoint sadece Admin rolüne açık.");
    }
}