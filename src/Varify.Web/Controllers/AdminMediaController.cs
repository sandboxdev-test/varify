using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Domain.Constants;
using Varify.Web.ViewModels.Admin;

namespace Varify.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Moderator}")]
public class AdminMediaController : Controller
{
    private readonly IMediaService _mediaService;

    public AdminMediaController(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }

    [HttpGet("/admin/media/pending")]
    public async Task<IActionResult> Pending([FromQuery] int page = 1)
    {
        const int pageSize = 20;
        var result = await _mediaService.GetPendingPagedAsync(page, pageSize);

        var viewModel = new AdminPendingMediaViewModel();

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        viewModel.MediaFiles = result.Data.Items
            .Select(x => new AdminMediaListItemViewModel
            {
                Id = x.Id,
                MatchIncidentId = x.MatchIncidentId,
                UploadedByUserId = x.UploadedByUserId,
                FileUrl = x.FileUrl,
                OriginalFileName = x.OriginalFileName,
                ContentType = x.ContentType,
                MediaType = x.MediaType,
                Status = x.Status,
                CreatedAt = x.CreatedAt
            })
            .ToList();

        viewModel.Pagination = new Varify.Web.ViewModels.Shared.PaginationViewModel
        {
            CurrentPage = result.Data.Page,
            TotalPages = result.Data.TotalPages,
            TotalCount = result.Data.TotalCount,
            ActionName = nameof(Pending),
            ControllerName = "AdminMedia",
            RouteValues = []
        };

        return View(viewModel);
    }

    [HttpPost("/admin/media/{id:int}/approve")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _mediaService.ApproveAsync(id, userId);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Pending));
        }

        TempData["SuccessMessage"] = "Medya onaylandı.";

        return RedirectToAction(nameof(Pending));
    }

    [HttpPost("/admin/media/{id:int}/reject")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _mediaService.RejectAsync(id, userId);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Pending));
        }

        TempData["SuccessMessage"] = "Medya reddedildi.";

        return RedirectToAction(nameof(Pending));
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost("/admin/media/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _mediaService.DeleteAsync(id, userId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Pending));
    }
}
