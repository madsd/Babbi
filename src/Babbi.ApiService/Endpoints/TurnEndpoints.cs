using Babbi.ApiService.AppData;
using Babbi.ApiService.Auth;
using Babbi.ApiService.Contracts;
using Babbi.ApiService.Services;

namespace Babbi.ApiService.Endpoints;

/// <summary>
/// Conversation turn endpoints.
/// </summary>
public static class TurnEndpoints
{
    public static void MapTurnEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/sessions/{sessionId}/turns", SubmitTurn)
            .WithName("SubmitTurn")
            .WithTags("turns")
            .Produces<BabbiTurn>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
    
    private static IResult SubmitTurn(
        string sessionId,
        UserTurn userTurn,
        HttpContext context,
        InMemoryConversationStore conversationStore,
        DemoSessionStore sessionStore,
        AppDataLoader appData,
        BabbiResponseComposer responseComposer,
        ILogger<UserTurn> logger)
    {
        var userId = context.User.GetUserId();
        if (userId is null)
        {
            return Results.Problem(
                title: "Unauthorized",
                detail: "Authentication required",
                statusCode: StatusCodes.Status401Unauthorized);
        }
        
        if (!conversationStore.ValidateSessionOwner(sessionId, userId))
        {
            return Results.Problem(
                title: "Not found",
                detail: "Session not found",
                statusCode: StatusCodes.Status404NotFound);
        }
        
        var session = conversationStore.GetSession(sessionId);
        if (session is null)
        {
            return Results.NotFound();
        }
        
        // Get user profile for language context
        var profile = sessionStore.GetProfile(userId);
        var targetLanguage = profile?.TargetLanguage ?? "fr";
        
        // Get avatar for persona
        var avatar = profile is not null 
            ? appData.GetAvatar(profile.AvatarId) 
            : appData.GetDefaultAvatar();
        
        // Get scenario for context
        var scenario = appData.GetScenario(session.ScenarioId);
        
        // Compose personalized response using BabbiResponseComposer
        var babbiTurn = responseComposer.ComposeResponse(
            userTurn, 
            targetLanguage, 
            avatar,
            scenario?.Title);
        
        // Store the turn
        conversationStore.AddTurn(sessionId, userTurn, babbiTurn);
        
        logger.LogInformation(
            "Turn submitted for session {SessionId} with avatar {AvatarId}", 
            sessionId, 
            avatar?.AvatarId ?? "default");
        
        return Results.Ok(babbiTurn);
    }
}
