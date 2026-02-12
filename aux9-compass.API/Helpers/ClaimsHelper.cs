using aux9_compass.API.Interfaces.Helpers;
using System.Security.Claims;

namespace aux9_compass.API.Helpers
{
    public sealed class ClaimsHelper : IClaimsHelper
    {
        private readonly IHttpContextAccessor accessor;

        public ClaimsHelper(IHttpContextAccessor accessor)
        {
            this.accessor = accessor;
        }

        public string? GetEmail(ClaimsPrincipal? user = null)
        {
            var principal = user ?? accessor.HttpContext?.User;
            return principal?.FindFirst("email")?.Value
                ?? principal?.FindFirst(ClaimTypes.Email)?.Value
                ?? principal?.FindFirst("preferred_username")?.Value
                ?? principal?.FindFirst("upn")?.Value;
        }

        public string? GetUserId(ClaimsPrincipal? user = null)
        {
            var principal = user ?? accessor.HttpContext?.User;
            return principal?.FindFirst("uid")?.Value
                ?? principal?.FindFirst("user_id")?.Value
                ?? principal?.FindFirst("sub")?.Value
                ?? principal?.Identity?.Name;
        }
    }
}
