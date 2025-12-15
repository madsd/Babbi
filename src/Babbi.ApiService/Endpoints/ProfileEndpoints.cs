using Babbi.ApiService.Auth;
using Babbi.ApiService.Contracts;

namespace Babbi.ApiService.Endpoints;

/// <summary>
/// User profile endpoints.
/// </summary>
public static class ProfileEndpoints
{
    public static void MapProfileEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/profile")
            .WithTags("profile");
        
        group.MapGet("/", GetProfile)
            .WithName("GetProfile")
            .Produces<UserProfile>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized);
        
        group.MapPut("/", UpdateProfile)
            .WithName("UpdateProfile")
            .Produces<UserProfile>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status400BadRequest);
    }
    
    private static IResult GetProfile(
        HttpContext context,
        DemoSessionStore sessionStore)
    {
        var userId = context.User.GetUserId();
        if (userId is null)
        {
            return Results.Problem(
                title: "Unauthorized",
                detail: "Authentication required",
                statusCode: StatusCodes.Status401Unauthorized);
        }
        
        var profile = sessionStore.GetProfile(userId);
        if (profile is null)
        {
            return Results.Problem(
                title: "Profile not found",
                detail: "User profile does not exist",
                statusCode: StatusCodes.Status404NotFound);
        }
        
        return Results.Ok(profile);
    }
    
    private static IResult UpdateProfile(
        UserProfileUpdate update,
        HttpContext context,
        DemoSessionStore sessionStore,
        ILogger<UserProfileUpdate> logger)
    {
        var userId = context.User.GetUserId();
        if (userId is null)
        {
            return Results.Problem(
                title: "Unauthorized",
                detail: "Authentication required",
                statusCode: StatusCodes.Status401Unauthorized);
        }
        
        // Validate language values
        if (update.NativeLanguage is not null && update.NativeLanguage != "en")
        {
            return Results.Problem(
                title: "Invalid native language",
                detail: "For MVP, native language must be 'en'",
                statusCode: StatusCodes.Status400BadRequest);
        }
        
        if (update.TargetLanguage is not null && update.TargetLanguage is not ("fr" or "es"))
        {
            return Results.Problem(
                title: "Invalid target language",
                detail: "For MVP, target language must be 'fr' or 'es'",
                statusCode: StatusCodes.Status400BadRequest);
        }
        
        var profile = sessionStore.UpdateProfile(userId, update);
        if (profile is null)
        {
            return Results.Problem(
                title: "Profile not found",
                detail: "User profile does not exist",
                statusCode: StatusCodes.Status404NotFound);
        }
        
        logger.LogInformation("Profile updated for user {UserId}", userId);
        return Results.Ok(profile);
    }
}
