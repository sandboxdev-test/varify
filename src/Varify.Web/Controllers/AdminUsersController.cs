using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Domain.Constants;
using Varify.Web.ViewModels.Admin;

namespace Varify.Web.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AdminUsersController : Controller
{
    private readonly IUserAdminService _userAdminService;

    public AdminUsersController(IUserAdminService userAdminService)
    {
        _userAdminService = userAdminService;
    }

    [HttpGet("/admin/users")]
    public async Task<IActionResult> Index([FromQuery] int page = 1)
    {
        const int pageSize = 20;
        var result = await _userAdminService.GetPagedAsync(page, pageSize);

        var viewModel = new AdminUserListViewModel();

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        viewModel.Users = result.Data.Items
            .Select(x => new AdminUserListItemViewModel
            {
                Id = x.Id,
                DisplayName = x.DisplayName,
                Email = x.Email,
                Role = x.Role,
                CreatedAt = x.CreatedAt,
                LastLoginAt = x.LastLoginAt,
                IsBanned = x.IsBanned,
                IsZinkMember = x.IsZinkMember
            })
            .ToList();

        viewModel.Pagination = new Varify.Web.ViewModels.Shared.PaginationViewModel
        {
            CurrentPage = result.Data.Page,
            TotalPages = result.Data.TotalPages,
            TotalCount = result.Data.TotalCount,
            ActionName = nameof(Index),
            ControllerName = "AdminUsers",
            RouteValues = []
        };

        return View(viewModel);
    }

    [HttpPost("/admin/users/{id}/role")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string id, [FromForm] string role)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Unauthorized();
        }

        var result = await _userAdminService.ChangeRoleAsync(id, role, actorUserId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/users/{id}/ban")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ban(string id)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Unauthorized();
        }

        var result = await _userAdminService.BanAsync(id, actorUserId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/users/{id}/unban")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unban(string id)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Unauthorized();
        }

        var result = await _userAdminService.UnbanAsync(id, actorUserId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/users/{id}/zink/grant")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GrantZinkMembership(string id)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Unauthorized();
        }

        var result = await _userAdminService.SetZinkMembershipAsync(id, true, actorUserId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/users/{id}/zink/revoke")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RevokeZinkMembership(string id)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Unauthorized();
        }

        var result = await _userAdminService.SetZinkMembershipAsync(id, false, actorUserId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
    }
}
