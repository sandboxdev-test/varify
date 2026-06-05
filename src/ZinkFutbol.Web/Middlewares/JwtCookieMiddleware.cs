namespace ZinkFutbol.Web.Middlewares;

public class JwtCookieMiddleware
{
    private const string AuthCookieName = "VARIFY_AUTH_TOKEN";

    private readonly RequestDelegate _next;

    public JwtCookieMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var hasAuthorizationHeader =
            context.Request.Headers.ContainsKey("Authorization");

        if (!hasAuthorizationHeader &&
            context.Request.Cookies.TryGetValue(AuthCookieName, out var token) &&
            !string.IsNullOrWhiteSpace(token))
        {
            context.Request.Headers.Authorization = $"Bearer {token}";
        }

        await _next(context);
    }
}