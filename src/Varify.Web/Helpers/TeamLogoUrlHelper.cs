namespace Varify.Web.Helpers;

public static class TeamLogoUrlHelper
{
    public static string? ToProxyUrl(string? logoUrl)
    {
        if (string.IsNullOrWhiteSpace(logoUrl))
        {
            return null;
        }

        if (!logoUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
            !logoUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return logoUrl;
        }

        return $"/team-logo?src={Uri.EscapeDataString(logoUrl)}";
    }
}
