using System.Text.RegularExpressions;

namespace Varify.Web.Helpers;

public static partial class VideoEmbedHelper
{
    public static bool TryGetYouTubeEmbedUrl(string url, out string embedUrl)
    {
        embedUrl = string.Empty;

        var match = YouTubeIdPattern().Match(url);

        if (!match.Success)
        {
            return false;
        }

        embedUrl = $"https://www.youtube-nocookie.com/embed/{match.Groups[1].Value}";

        return true;
    }

    [GeneratedRegex(@"(?:youtube\.com/(?:watch\?v=|shorts/|embed/)|youtu\.be/)([A-Za-z0-9_-]{11})")]
    private static partial Regex YouTubeIdPattern();
}
