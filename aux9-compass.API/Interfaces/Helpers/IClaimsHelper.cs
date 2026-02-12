using System.Security.Claims;

namespace aux9_compass.API.Interfaces.Helpers
{
    public interface IClaimsHelper
    {
        string? GetEmail(ClaimsPrincipal? user = null);
        string? GetUserId(ClaimsPrincipal? user = null);
    }
}
