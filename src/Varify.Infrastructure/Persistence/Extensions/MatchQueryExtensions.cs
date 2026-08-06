using Varify.Domain.Entities;
using Varify.Domain.Enums;

namespace Varify.Infrastructure.Persistence.Extensions;

internal static class MatchQueryExtensions
{
    public static IQueryable<Match> NotDeleted(this IQueryable<Match> query)
    {
        return query.Where(x => !x.IsDeleted);
    }

    public static IQueryable<Match> VisibleTo(this IQueryable<Match> query, bool canViewRestricted)
    {
        return canViewRestricted
            ? query
            : query.Where(x => x.Visibility == MatchVisibility.Public);
    }
}
