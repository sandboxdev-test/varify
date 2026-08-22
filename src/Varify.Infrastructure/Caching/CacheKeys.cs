using Microsoft.Extensions.Caching.Memory;

namespace Varify.Infrastructure.Caching;

public static class CacheKeys
{
    public const string TeamsAll = "teams:all";

    public const string LeaguesAll = "leagues:all";

    public const string ActiveSeason = "seasons:active";

    public const string HomeFeedPublic = "home:feed:public";

    public const string HomeFeedRestricted = "home:feed:restricted";

    public const string AdminDashboard = "admin:dashboard";

    public const string StatsPublic = "stats:public";

    public const string StatsRestricted = "stats:restricted";

    public static void ClearHomeFeed(this IMemoryCache cache)
    {
        cache.Remove(HomeFeedPublic);
        cache.Remove(HomeFeedRestricted);
    }
}
