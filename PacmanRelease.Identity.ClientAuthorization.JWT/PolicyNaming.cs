using System;

namespace PacmanRelease.Identity.ClientAuthorization.JWT;

public static class PolicyNaming
{
    public const string AdminAccessRole = "Admin";
    public const string ServiceTokenRole = "Service";
    public const string AdminPolicyName = "StrictAccessPolicy";

    public const string StageAccessClaimName = "pacman/stage";
}
