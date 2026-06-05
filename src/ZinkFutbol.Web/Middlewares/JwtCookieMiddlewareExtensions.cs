namespace ZinkFutbol.Web.Middlewares;

public static class JwtCookieMiddlewareExtensions
{
    public static IApplicationBuilder UseJwtCookieAuthentication(
        this IApplicationBuilder app)
    {
        return app.UseMiddleware<JwtCookieMiddleware>();
    }
}