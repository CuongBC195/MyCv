using System.Security.Claims;

namespace MyCV.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? user.FindFirstValue("sub")
                 ?? user.FindFirstValue(ClaimTypes.Name);
        return Guid.TryParse(id, out var guid) ? guid : Guid.Empty;
    }
}

