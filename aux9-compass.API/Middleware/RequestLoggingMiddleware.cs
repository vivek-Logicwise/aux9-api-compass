using System.Diagnostics;
using System.Security.Claims;
using Microsoft.Extensions.Options;

namespace aux9_compass.API.Middleware
{
    public sealed class RequestLoggingOptions
    {
        public int SlowRequestThresholdMs { get; set; } = 1000;
    }

    public sealed class RequestLoggingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<RequestLoggingMiddleware> logger;
        private readonly RequestLoggingOptions options;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger,
            IOptions<RequestLoggingOptions>? options = null)
        {
            this.next = next;
            this.logger = logger;
            this.options = options?.Value ?? new RequestLoggingOptions();
        }

        public async Task Invoke(HttpContext context)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                await next(context);
            }
            finally
            {
                sw.Stop();
                var status = context.Response.StatusCode;
                var elapsedMs = sw.Elapsed.TotalMilliseconds;
                var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? context.User?.Identity?.Name
                    ?? "anonymous";

                if (elapsedMs >= options.SlowRequestThresholdMs)
                {
                    logger.LogWarning("[SlowRequest] {Method} {Path} => {Status} in {ElapsedMs} ms | user={User}",
                        context.Request.Method,
                        context.Request.Path.Value,
                        status,
                        (int)elapsedMs,
                        userId);
                }
            }
        }
    }

    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
            => app.UseMiddleware<RequestLoggingMiddleware>();
    }
}
