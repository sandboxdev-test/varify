using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Domain.Constants;
using Varify.Web.ViewModels.Admin;

namespace Varify.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Moderator}")]
public class AdminIncidentsController : Controller
{
    private readonly IMatchIncidentService _incidentService;

    public AdminIncidentsController(IMatchIncidentService incidentService)
    {
        _incidentService = incidentService;
    }

    [HttpGet("/admin/incidents/pending")]
    public async Task<IActionResult> Pending([FromQuery] int page = 1)
    {
        const int pageSize = 20;
        var result = await _incidentService.GetPendingPagedAsync(page, pageSize);

        var viewModel = new AdminPendingIncidentsViewModel();

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        viewModel.Incidents = result.Data.Items
            .Select(x => new AdminIncidentListItemViewModel
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.MatchTitle,
                Minute = x.Minute,
                ExtraMinute = x.ExtraMinute,
                IncidentType = x.IncidentType,
                Title = x.Title,
                RefereeDecision = x.RefereeDecision,
                VarDecision = x.VarDecision,
                Status = x.Status,
                CommentCount = x.CommentCount,
                VoteCount = x.VoteCount,
                CreatedAt = x.CreatedAt
            })
            .ToList();

        viewModel.Pagination = new Varify.Web.ViewModels.Shared.PaginationViewModel
        {
            CurrentPage = result.Data.Page,
            TotalPages = result.Data.TotalPages,
            TotalCount = result.Data.TotalCount,
            ActionName = nameof(Pending),
            ControllerName = "AdminIncidents",
            RouteValues = []
        };

        return View(viewModel);
    }

    [HttpPost("/admin/incidents/{id:int}/approve")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _incidentService.ApproveAsync(id, userId);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Pending));
        }

        TempData["SuccessMessage"] = "Pozisyon onaylandı.";

        return RedirectToAction(nameof(Pending));
    }

    [HttpPost("/admin/incidents/{id:int}/reject")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _incidentService.RejectAsync(id, userId);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Pending));
        }

        TempData["SuccessMessage"] = "Pozisyon reddedildi.";

        return RedirectToAction(nameof(Pending));
    }
}
