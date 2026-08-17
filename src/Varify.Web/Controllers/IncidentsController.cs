using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Comments;
using Varify.Application.DTOs.Incidents;
using Varify.Application.DTOs.Votes;
using Varify.Domain.Constants;
using Varify.Domain.Enums;
using Varify.Web.Extensions;
using Varify.Web.ViewModels.Incidents;

namespace Varify.Web.Controllers;

public class IncidentsController : Controller
{
    private readonly IMatchIncidentService _incidentService;
    private readonly IMatchService _matchService;
    private readonly IMediaService _mediaService;
    private readonly ICommentService _commentService;
    private readonly IVoteService _voteService;

    public IncidentsController(
        IMatchIncidentService incidentService,
        IMatchService matchService,
        IMediaService mediaService,
        ICommentService commentService,
        IVoteService voteService)
    {
        _incidentService = incidentService;
        _matchService = matchService;
        _mediaService = mediaService;
        _commentService = commentService;
        _voteService = voteService;
    }

    [HttpGet("/incidents/{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var isAdminOrModerator =
            User.IsInRole(Varify.Domain.Constants.RoleNames.Admin) ||
            User.IsInRole(Varify.Domain.Constants.RoleNames.Moderator);

        var result = await _incidentService.GetByIdAsync(id, userId, isAdminOrModerator);

        if (!result.Success || result.Data is null)
        {
            return NotFound();
        }

        var matchVisibilityResult = await _matchService.GetByIdAsync(result.Data.MatchId, User.CanViewRestrictedMatches());

        if (!matchVisibilityResult.Success)
        {
            return NotFound();
        }

        var viewModel = new IncidentDetailPageViewModel
        {
            Id = result.Data.Id,
            MatchId = result.Data.MatchId,
            MatchTitle = result.Data.MatchTitle,
            LeagueName = result.Data.LeagueName,
            SeasonName = result.Data.SeasonName,
            Minute = result.Data.Minute,
            ExtraMinute = result.Data.ExtraMinute,
            IncidentType = result.Data.IncidentType,
            Title = result.Data.Title,
            Description = result.Data.Description,
            RefereeDecision = result.Data.RefereeDecision,
            VarDecision = result.Data.VarDecision,
            Status = result.Data.Status,
            CreatedAt = result.Data.CreatedAt,

            VoteSummary = result.Data.VoteSummary is null
                ? null
                : new IncidentVoteSummaryViewModel
                {
                    TotalVotes = result.Data.VoteSummary.TotalVotes,
                    YesVotes = result.Data.VoteSummary.YesVotes,
                    NoVotes = result.Data.VoteSummary.NoVotes,
                    YesPercentage = result.Data.VoteSummary.YesPercentage,
                    NoPercentage = result.Data.VoteSummary.NoPercentage,
                    CurrentUserVote = result.Data.VoteSummary.CurrentUserVote
                },

            MediaFiles = result.Data.MediaFiles
                .Select(x => new IncidentMediaViewModel
                {
                    Id = x.Id,
                    FileUrl = x.FileUrl,
                    OriginalFileName = x.OriginalFileName,
                    ContentType = x.ContentType,
                    MediaType = x.MediaType,
                    Status = x.Status
                })
                .ToList(),

            Comments = result.Data.Comments
                .Select(MapComment)
                .ToList()
        };

        return View(viewModel);
    }

    [Authorize]
    [HttpGet("/matches/{matchId:int}/incidents/create")]
    public async Task<IActionResult> Create(int matchId)
    {
        var matchResult = await _matchService.GetByIdAsync(matchId, User.CanViewRestrictedMatches());

        if (!matchResult.Success || matchResult.Data is null)
        {
            return NotFound();
        }

        var viewModel = new IncidentCreateViewModel
        {
            MatchId = matchId,
            MatchTitle = $"{matchResult.Data.HomeTeamName} - {matchResult.Data.AwayTeamName}",
            Minute = 1,
            IncidentType = IncidentType.Penalty,
            RefereeDecision = RefereeDecision.PlayOn,
            VarDecision = VarDecision.NotChecked
        };

        return View(viewModel);
    }

    [Authorize]
    [HttpPost("/matches/{matchId:int}/incidents/create")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("write")]
    public async Task<IActionResult> Create(
        int matchId,
        [FromForm] IncidentCreateViewModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        model.MatchId = matchId;

        var matchVisibilityResult = await _matchService.GetByIdAsync(matchId, User.CanViewRestrictedMatches());

        if (!matchVisibilityResult.Success)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await FillMatchTitleAsync(model);
            return View(model);
        }

        var isAdminOrModerator = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Moderator);

        var result = await _incidentService.CreateAsync(
            new IncidentCreateDto
            {
                MatchId = matchId,
                Minute = model.Minute,
                ExtraMinute = model.ExtraMinute,
                IncidentType = model.IncidentType,
                Title = model.Title,
                Description = model.Description,
                RefereeDecision = model.RefereeDecision,
                VarDecision = model.VarDecision
            },
            userId,
            isAdminOrModerator);

        if (!result.Success || result.Data is null)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            await FillMatchTitleAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] = isAdminOrModerator
            ? "Pozisyon eklendi ve onaylandı."
            : "Pozisyon eklendi. Admin onayından sonra maç sayfasında görünecek.";

        return RedirectToAction(nameof(Detail), new { id = result.Data.Id });
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet("/incidents/{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var result = await _incidentService.GetByIdAsync(id, userId, isAdminOrModerator: true);

        if (!result.Success || result.Data is null)
        {
            return NotFound();
        }

        var incident = result.Data;

        var viewModel = new IncidentEditViewModel
        {
            Id = incident.Id,
            MatchId = incident.MatchId,
            MatchTitle = incident.MatchTitle,
            Minute = incident.Minute,
            ExtraMinute = incident.ExtraMinute,
            IncidentType = Enum.Parse<IncidentType>(incident.IncidentType),
            Title = incident.Title,
            Description = incident.Description,
            RefereeDecision = Enum.Parse<RefereeDecision>(incident.RefereeDecision),
            VarDecision = Enum.Parse<VarDecision>(incident.VarDecision)
        };

        return View(viewModel);
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost("/incidents/{id:int}/edit")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("write")]
    public async Task<IActionResult> Edit(int id, [FromForm] IncidentEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _incidentService.UpdateAsync(
            id,
            new IncidentUpdateDto
            {
                Minute = model.Minute,
                ExtraMinute = model.ExtraMinute,
                IncidentType = model.IncidentType,
                Title = model.Title,
                Description = model.Description,
                RefereeDecision = model.RefereeDecision,
                VarDecision = model.VarDecision
            },
            userId);

        if (!result.Success || result.Data is null)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = "Pozisyon güncellendi.";

        return RedirectToAction(nameof(Detail), new { id });
    }

    [Authorize]
    [HttpPost("/incidents/{id:int}/media/upload")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(100 * 1024 * 1024)]
    [EnableRateLimiting("write")]
    public async Task<IActionResult> UploadMedia(int id, IFormFile file)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        if (file is null || file.Length == 0)
        {
            TempData["ErrorMessage"] = "Lütfen bir görsel veya video dosyası seç.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        var isAdminOrModerator =
            User.IsInRole(Varify.Domain.Constants.RoleNames.Admin) ||
            User.IsInRole(Varify.Domain.Constants.RoleNames.Moderator);

        var result = await _mediaService.UploadIncidentMediaAsync(
            id,
            file,
            userId,
            isAdminOrModerator);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["SuccessMessage"] = "Medya başarıyla yüklendi.";

        return RedirectToAction(nameof(Detail), new { id });
    }

    [Authorize]
    [HttpPost("/incidents/{id:int}/media/link")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("write")]
    public async Task<IActionResult> AddMediaLink(int id, string url)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(url))
        {
            TempData["ErrorMessage"] = "Lütfen bir video linki gir.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        var isAdminOrModerator =
            User.IsInRole(Varify.Domain.Constants.RoleNames.Admin) ||
            User.IsInRole(Varify.Domain.Constants.RoleNames.Moderator);

        var result = await _mediaService.AddExternalVideoLinkAsync(
            id,
            url,
            userId,
            isAdminOrModerator);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["SuccessMessage"] = "Video linki başarıyla eklendi.";

        return RedirectToAction(nameof(Detail), new { id });
    }

    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Moderator}")]
    [HttpPost("/incidents/{id:int}/media/{mediaId:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMedia(int id, int mediaId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _mediaService.DeleteAsync(mediaId, userId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Detail), new { id });
    }

    [Authorize]
    [HttpPost("/incidents/{id:int}/comments/create")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("write")]
    public async Task<IActionResult> CreateComment(
        int id,
        [FromForm] string content,
        [FromForm] string? expertName)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            TempData["ErrorMessage"] = "Yorum içeriği boş olamaz.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        var isAdminOrModerator = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Moderator);

        var result = await _commentService.CreateAsync(
            id,
            new CommentCreateDto
            {
                Content = content,
                ExpertName = expertName
            },
            userId,
            isAdminOrModerator);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["SuccessMessage"] = "Yorum eklendi.";

        return RedirectToAction(nameof(Detail), new { id });
    }

    [Authorize]
    [HttpPost("/comments/{commentId:int}/replies/create")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("write")]
    public async Task<IActionResult> CreateReply(
        int commentId,
        [FromForm] int incidentId,
        [FromForm] string content)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            TempData["ErrorMessage"] = "Cevap içeriği boş olamaz.";
            return RedirectToAction(nameof(Detail), new { id = incidentId });
        }

        var result = await _commentService.ReplyAsync(
            commentId,
            new CommentCreateDto
            {
                Content = content
            },
            userId);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Detail), new { id = incidentId });
        }

        TempData["SuccessMessage"] = "Cevap eklendi.";

        return RedirectToAction(nameof(Detail), new { id = incidentId });
    }

    [Authorize]
    [HttpPost("/incidents/{id:int}/votes")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("write")]
    public async Task<IActionResult> Vote(
        int id,
        [FromForm] VoteType voteType)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _voteService.VoteAsync(
            id,
            new VoteCreateDto
            {
                VoteType = voteType
            },
            userId);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["SuccessMessage"] = "Oyun kaydedildi.";

        return RedirectToAction(nameof(Detail), new { id });
    }

    [Authorize(Roles = Varify.Domain.Constants.RoleNames.Admin)]
    [HttpPost("/incidents/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _incidentService.DeleteAsync(id, userId);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["SuccessMessage"] = "Pozisyon silindi.";

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost("/comments/{commentId:int}/edit")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("write")]
    public async Task<IActionResult> EditComment(
        int commentId,
        [FromForm] int incidentId,
        [FromForm] string content,
        [FromForm] string? expertName)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            TempData["ErrorMessage"] = "Yorum içeriği boş olamaz.";
            return RedirectToAction(nameof(Detail), new { id = incidentId });
        }

        var isAdminOrModerator = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Moderator);

        var result = await _commentService.UpdateAsync(
            commentId,
            new CommentUpdateDto
            {
                Content = content,
                ExpertName = expertName
            },
            userId,
            isAdminOrModerator);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Detail), new { id = incidentId });
    }

    [Authorize]
    [HttpPost("/comments/{commentId:int}/delete")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("write")]
    public async Task<IActionResult> DeleteComment(int commentId, [FromForm] int incidentId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var isAdminOrModerator =
            User.IsInRole(Varify.Domain.Constants.RoleNames.Admin) ||
            User.IsInRole(Varify.Domain.Constants.RoleNames.Moderator);

        var result = await _commentService.DeleteAsync(commentId, userId, isAdminOrModerator);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Detail), new { id = incidentId });
        }

        TempData["SuccessMessage"] = "Yorum silindi.";

        return RedirectToAction(nameof(Detail), new { id = incidentId });
    }

    private async Task FillMatchTitleAsync(IncidentCreateViewModel model)
    {
        var matchResult = await _matchService.GetByIdAsync(model.MatchId, User.CanViewRestrictedMatches());

        if (matchResult.Success && matchResult.Data is not null)
        {
            model.MatchTitle = $"{matchResult.Data.HomeTeamName} - {matchResult.Data.AwayTeamName}";
        }
    }

    private static IncidentCommentViewModel MapComment(CommentDto comment)
    {
        return new IncidentCommentViewModel
        {
            Id = comment.Id,
            UserId = comment.UserId,
            DisplayName = comment.DisplayName,
            ParentCommentId = comment.ParentCommentId,
            Content = comment.Content,
            LikeCount = comment.LikeCount,
            ExpertName = comment.ExpertName,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt,
            Replies = comment.Replies.Select(MapComment).ToList()
        };
    }

    private void AddErrorsToModelState(List<string> errors, string fallbackMessage)
    {
        if (errors.Any())
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return;
        }

        ModelState.AddModelError(string.Empty, fallbackMessage);
    }
}
