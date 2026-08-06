using System.Security.Claims;
using Varify.Domain.Constants;

namespace Varify.Web.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static bool CanViewRestrictedMatches(this ClaimsPrincipal user)
    {
        return user.IsInRole(RoleNames.Admin) ||
            user.IsInRole(RoleNames.Moderator) ||
            string.Equals(user.FindFirstValue(ClaimNames.IsZinkMember), "true", StringComparison.OrdinalIgnoreCase);
    }
}
