namespace FinBean.Authentication;

/// <summary>
///     Application roles as issued by Keycloak (realm roles). An account has at least one of them and may have both.
///     Use with <c>[Authorize(Roles = AppRoles.Admin)]</c>; multiple roles (any of) via <see cref="Any" />.
/// </summary>
public static class AppRoles
{
    public const string User = "User";
    public const string Admin = "Admin";

    /// <summary>Comma separated list for <c>[Authorize(Roles = ...)]</c>: satisfied by either role.</summary>
    public const string Any = User + "," + Admin;

    /// <summary>The token claim that carries the realm roles (see the Keycloak realm role mapper).</summary>
    public const string ClaimType = "roles";
}