using System.Text;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;

namespace Varify.Web.Controllers;

public class SitemapController : Controller
{
    private readonly IMatchService _matchService;

    public SitemapController(IMatchService matchService)
    {
        _matchService = matchService;
    }

    [HttpGet("/sitemap.xml")]
    public async Task<IActionResult> Index()
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";

        var urls = new List<(string Path, string ChangeFreq, string Priority)>
        {
            ("/", "daily", "1.0"),
            ("/matches", "daily", "0.9"),
            ("/teams", "weekly", "0.7"),
            ("/leagues", "weekly", "0.6"),
            ("/istatistikler", "daily", "0.6")
        };

        var matchesResult = await _matchService.GetAllAsync(canViewRestricted: false);

        if (matchesResult.Success && matchesResult.Data is not null)
        {
            urls.AddRange(matchesResult.Data.Select(x => ($"/matches/{x.Id}", "weekly", "0.5")));
        }

        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");

        foreach (var (path, changeFreq, priority) in urls)
        {
            sb.AppendLine("  <url>");
            sb.AppendLine($"    <loc>{baseUrl}{path}</loc>");
            sb.AppendLine($"    <changefreq>{changeFreq}</changefreq>");
            sb.AppendLine($"    <priority>{priority}</priority>");
            sb.AppendLine("  </url>");
        }

        sb.AppendLine("</urlset>");

        return Content(sb.ToString(), "application/xml", Encoding.UTF8);
    }
}
