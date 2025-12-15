using Babbi.ApiService.Auth;
using Babbi.ApiService.Contracts;

namespace Babbi.ApiService.Endpoints;

/// <summary>
/// Demo login endpoints for Phase 0.
/// </summary>
public static class DemoLoginEndpoints
{
    public static void MapDemoLoginEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/demo-login", HandleDemoLogin)
            .WithName("DemoLogin")
            .WithTags("auth")
            .Produces<DemoLoginResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);
    }
    
    private static IResult HandleDemoLogin(
        DemoLoginRequest request,
        DemoSessionStore sessionStore,
        ILogger<DemoLoginRequest> logger)
    {
        if (string.IsNullOrWhiteSpace(request.DisplayName))
        {
            return Results.Problem(
                title: "Invalid request",
                detail: "Display name is required",
                statusCode: StatusCodes.Status400BadRequest);
        }
        
        var (token, profile) = sessionStore.CreateSession(request.DisplayName);
        
        logger.LogInformation("Demo login created for user {UserId} ({DisplayName})", 
            profile.UserId, profile.DisplayName);
        
        return Results.Ok(new DemoLoginResponse(token, profile));
    }
}

/// <summary>
/// Demo login response including the auth token.
/// </summary>
public record DemoLoginResponse(string Token, UserProfile Profile);
