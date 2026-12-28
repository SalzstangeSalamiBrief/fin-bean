using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace FinBean.Authentication.Services;

/// <summary>
/// Resolves the identity of the currently authenticated user from validated request claims.
/// Implementations must never trust request input/headers directly.
/// </summary>
public class CurrentUserService(IHttpContextAccessor httpContextAccessor)
{
    
    /// <summary>
    /// Whether the current request has a validated, authenticated user.
    /// </summary>
    public bool IsAuthenticated => httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    /// <summary>
    /// The authenticated user's identifier (the JWT `sub`/NameIdentifier claim) as a <see cref="Guid"/>.
    /// Only valid for authenticated requests (e.g. behind <c>[Authorize]</c>); throws otherwise.
    /// </summary>
    /// <exception cref="InvalidOperationException">The user id claim is missing or not a valid GUID.</exception>
    public Guid UserId
    {
        get
        {
            var rawUserId = UserIdRaw;
            if (rawUserId is null)
            {
                throw new InvalidOperationException(
                    "No user id claim found. UserId must only be accessed on authenticated requests.");
            }

            if (!Guid.TryParse(rawUserId, out var userId))
            {
                throw new InvalidOperationException("The user id claim is not a valid GUID.");
            }

            return userId;
        }
    }

    private string? UserIdRaw =>
        httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? httpContextAccessor.HttpContext?.User.FindFirstValue("sub");

    /// <summary>
    /// The roles of the authenticated user taken from the validated token (see <see cref="AppRoles"/>).
    /// </summary>
    public IReadOnlyCollection<string> Roles =>
        httpContextAccessor.HttpContext?.User.FindAll(AppRoles.ClaimType).Select(c => c.Value).ToArray() ?? [];

    public bool IsInRole(string role) => httpContextAccessor.HttpContext?.User.IsInRole(role) ?? false;

    public bool IsAdmin => IsInRole(AppRoles.Admin);
}
