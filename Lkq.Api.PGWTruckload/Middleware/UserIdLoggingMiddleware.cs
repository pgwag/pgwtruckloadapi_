using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Context;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Lkq.Api.PGWTruckload.Middleware
{
    // Middleware (example)
    public class UserIdLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public UserIdLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            //var userId = httpContext.User?.Identity?.Name ?? "Anonymous";
            var userId = httpContext.Request.Headers["ValidUserId"].FirstOrDefault() ?? "Anonymous";

            using (LogContext.PushProperty("UserId", userId))
            {
                Log.Information("Middleware injected UserId: {UserId}", userId);// for testing
                await _next(httpContext);
            }
        }
    }

}
