using System.Security.Claims;

namespace Babbi.ApiService.Auth;

/// <summary>
/// Middleware that validates demo auth tokens and sets user identity.
/// </summary>
public class DemoAuthMiddleware
{
    private readonly RequestDelegate _next;
    private const string AuthHeader = "X-Demo-Token";
    
    public DemoAuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    
    public async Task InvokeAsync(HttpContext context, DemoSessionStore sessionStore)
    {
        // Skip auth for health checks and demo login
        var path = context.Request.Path.Value?.ToLowerInvariant();
        if (path is "/api/health" or "/api/demo-login" or "/health" or "/alive")
        {
            await _next(context);
            return;
        }
        
        // Check for demo token
        if (context.Request.Headers.TryGetValue(AuthHeader, out var tokenValues))
        {
            var token = tokenValues.FirstOrDefault();
            if (!string.IsNullOrEmpty(token))
            {
                var userId = sessionStore.ValidateToken(token);
                if (userId is not null)
                {
                    // Set user identity
                    var claims = new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, userId),
                        new Claim("demo_token", token)
                    };
                    var identity = new ClaimsIdentity(claims, "DemoAuth");
                    context.User = new ClaimsPrincipal(identity);
                }
            }
        }
        
        await _next(context);
    }
}

/// <summary>
/// Extension methods for demo auth.
/// </summary>
public static class DemoAuthExtensions
{
    /// <summary>
    /// Adds demo auth services.
    /// </summary>
    public static IServiceCollection AddDemoAuth(this IServiceCollection services)
    {
        services.AddSingleton<DemoSessionStore>();
        return services;
    }
    
    /// <summary>
    /// Uses demo auth middleware.
    /// </summary>
    public static IApplicationBuilder UseDemoAuth(this IApplicationBuilder app)
    {
        return app.UseMiddleware<DemoAuthMiddleware>();
    }
    
    /// <summary>
    /// Gets the current user ID from the claims.
    /// </summary>
    public static string? GetUserId(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.NameIdentifier);
    }
    
    /// <summary>
    /// Checks if the user is authenticated.
    /// </summary>
    public static bool IsAuthenticated(this ClaimsPrincipal user)
    {
        return user.Identity?.IsAuthenticated == true;
    }
}
