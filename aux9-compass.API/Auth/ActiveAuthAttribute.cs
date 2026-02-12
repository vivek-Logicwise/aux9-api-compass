using aux9_compass.API.Interfaces.Helpers;
using aux9_compass.DAL.Interfaces;
using Ganss.Xss;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace aux9_compass.API.Auth
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false)]
    public sealed class ActiveAuthAttribute : Attribute, IAsyncAuthorizationFilter
    {
        private readonly string appName;

        public ActiveAuthAttribute(string appName)
        {
            this.appName = appName;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var services = context.HttpContext.RequestServices;
            var claimsHelper = services.GetRequiredService<IClaimsHelper>();
            var authorizationRepository = services.GetRequiredService<IAuthorizationRepository>();
            var sanitizer = services.GetRequiredService<IHtmlSanitizer>();
            var cache = services.GetRequiredService<IMemoryCache>();

            var email = claimsHelper.GetEmail();
            if (string.IsNullOrWhiteSpace(email))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var normEmail = sanitizer.Sanitize(email).Trim().ToLowerInvariant();
            var normApp = appName.Trim().ToLowerInvariant();
            var cacheKey = $"auth:{normEmail}:{normApp}";

            if (!cache.TryGetValue(cacheKey, out bool isAuthorized))
            {
                isAuthorized = await authorizationRepository
                    .IsUserAuthorizedAsync(normEmail, normApp, context.HttpContext.RequestAborted);

                cache.Set(cacheKey, isAuthorized, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = isAuthorized ? TimeSpan.FromMinutes(20) : TimeSpan.FromSeconds(60),
                    Size = 1
                });
            }

            if (!isAuthorized)
            {
                context.Result = new UnauthorizedResult();
            }
        }
    }
}
