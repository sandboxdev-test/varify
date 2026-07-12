using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Domain.Constants;
using Varify.Web.ViewModels.Admin;

namespace Varify.Web.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AdminAuditLogController : Controller
{
    private readonly IAuditLogService _auditLogService;

    public AdminAuditLogController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    [HttpGet("/admin/audit-log")]
    public async Task<IActionResult> Index([FromQuery] int page = 1)
    {
        const int pageSize = 20;
        var result = await _auditLogService.GetPagedAsync(page, pageSize);

        var viewModel = new AdminAuditLogListViewModel();

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        viewModel.Logs = result.Data.Items
            .Select(x => new AdminAuditLogItemViewModel
            {
                Id = x.Id,
                ActorUserId = x.ActorUserId,
                ActorDisplayName = x.ActorDisplayName,
                Action = x.Action,
                EntityType = x.EntityType,
                EntityId = x.EntityId,
                Details = x.Details,
                CreatedAt = x.CreatedAt
            })
            .ToList();

        viewModel.Pagination = new Varify.Web.ViewModels.Shared.PaginationViewModel
        {
            CurrentPage = result.Data.Page,
            TotalPages = result.Data.TotalPages,
            TotalCount = result.Data.TotalCount,
            ActionName = nameof(Index),
            ControllerName = "AdminAuditLog",
            RouteValues = []
        };

        return View(viewModel);
    }
}
