using Microsoft.Extensions.Options;
using Varify.Infrastructure.FileStorage;

namespace Varify.Web.Middlewares;

public class SecurityHeadersMiddleware(RequestDelegate next, IOptions<R2Options> r2Options)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var mediaOrigin = r2Options.Value.IsConfigured
            ? " " + new Uri(r2Options.Value.PublicBaseUrl).GetLeftPart(UriPartial.Authority)
            : string.Empty;

        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
        context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
        context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        context.Response.Headers["Content-Security-Policy"] =
            "default-src 'self'; " +
            "style-src 'self'; " +
            "script-src 'self'; " +
            $"img-src 'self' data:{mediaOrigin}; " +
            $"media-src 'self'{mediaOrigin}; " +
            "frame-src 'self' https://www.youtube-nocookie.com; " +
            "font-src 'self'; " +
            "connect-src 'self'";

        await next(context);
    }
}

public static class SecurityHeadersMiddlewareExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
        => app.UseMiddleware<SecurityHeadersMiddleware>();
}
