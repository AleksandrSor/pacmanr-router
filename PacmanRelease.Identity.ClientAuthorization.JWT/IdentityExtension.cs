using System;
using System.Linq;
using System.Security.Claims;

namespace PacmanRelease.Identity.ClientAuthorization.JWT;

public static class IdentityExtension
{
    /// <summary>
    /// Checks if the user has access to a specific stage.
    /// </summary>
    /// <param name="user">The ClaimsPrincipal representing the user.</param>
    /// <param name="stageNumber">The stage number to check access for.</param>
    /// <returns>True if the user has access to the stage, otherwise false.</returns>
    /// <remarks>
    /// This method checks if the user is authenticated and has a claim for the specified stage.
    /// It does not check for admin or service roles, as those are handled separately.
    /// </remarks>
    /// <example>
    /// <code>
    /// var hasAccess = user.HasRightOnStage("stage1");
    /// </code>
    /// </example>
    /// <seealso cref="PolicyNaming.StageAccessClaimName"/>
    /// <seealso cref="ClaimsPrincipal.IsInRole(string)"/>
    /// <seealso cref="ClaimsPrincipal.IsAdmin()"/>
    /// <seealso cref="ClaimsPrincipal.HasRightOnStage(ClaimsPrincipal, string)"/>
    public static bool HasRightOnStage(this ClaimsPrincipal user, string stageNumber)
    {
        if (!user.Identity.IsAuthenticated || user.Claims == null)
        {
            return false;
        }

        var stageClaim = user.Claims.FirstOrDefault(claim => claim.Type == PolicyNaming.StageAccessClaimName && claim.Value == stageNumber);

        return (stageClaim != null);
    }

    public static bool IsInRole(this ClaimsPrincipal user, string role)
    {
        if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
        {
            return false;
        }

        return user.Claims.Any(c => c.Type == ClaimTypes.Role && c.Value.Equals(role, StringComparison.OrdinalIgnoreCase));
    }

    // Check if the user is an admin or has service token role
    public static bool IsAdmin(this ClaimsPrincipal user)
    {
        if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
        {
            return false;
        }

        return user.IsInRole(PolicyNaming.AdminAccessRole) || user.IsInRole(PolicyNaming.ServiceTokenRole);
    }

}
