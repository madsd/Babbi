using Babbi.ApiService.AppData;
using Babbi.ApiService.Auth;
using Babbi.ApiService.Contracts;
using Babbi.ApiService.Services;

namespace Babbi.ApiService.Endpoints;

/// <summary>
/// Conversation session endpoints.
/// </summary>
public static class SessionEndpoints
{
    public static void MapSessionEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/sessions", CreateSession)
            .WithName("CreateSession")
            .WithTags("sessions")
            .Produces<ConversationSession>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status400BadRequest);
        
        routes.MapGet("/api/sessions/{sessionId}", GetSession)
            .WithName("GetSession")
            .WithTags("sessions")
            .Produces<ConversationSession>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);
        
        routes.MapGet("/api/sessions/{sessionId}/transcript", GetTranscript)
            .WithName("GetTranscript")
            .WithTags("sessions")
            .Produces<TranscriptResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
    
    private static IResult CreateSession(
        CreateSessionRequest request,
        HttpContext context,
        AppDataLoader appData,
        InMemoryConversationStore conversationStore,
        ILogger<CreateSessionRequest> logger)
    {
        var userId = context.User.GetUserId();
        if (userId is null)
        {
            return Results.Problem(
                title: "Unauthorized",
                detail: "Authentication required",
                statusCode: StatusCodes.Status401Unauthorized);
        }
        
        // Validate scenario exists
        var scenario = appData.GetScenario(request.ScenarioId);
        if (scenario is null)
        {
            return Results.Problem(
                title: "Invalid scenario",
                detail: $"Scenario '{request.ScenarioId}' not found",
                statusCode: StatusCodes.Status400BadRequest);
        }
        
        // Validate mode
        if (request.Mode is not ("voice" or "no-mic-demo"))
        {
            return Results.Problem(
                title: "Invalid mode",
                detail: "Mode must be 'voice' or 'no-mic-demo'",
                statusCode: StatusCodes.Status400BadRequest);
        }
        
        var session = conversationStore.CreateSession(userId, request.ScenarioId, request.Mode);
        
        logger.LogInformation("Session {SessionId} created for user {UserId} with scenario {ScenarioId}",
            session.SessionId, userId, request.ScenarioId);
        
        return Results.Ok(session);
    }
    
    private static IResult GetSession(
        string sessionId,
        HttpContext context,
        InMemoryConversationStore conversationStore)
    {
        var userId = context.User.GetUserId();
        if (userId is null || !conversationStore.ValidateSessionOwner(sessionId, userId))
        {
            return Results.Problem(
                title: "Not found",
                detail: "Session not found",
                statusCode: StatusCodes.Status404NotFound);
        }
        
        var session = conversationStore.GetSession(sessionId);
        return session is not null 
            ? Results.Ok(session) 
            : Results.NotFound();
    }
    
    private static IResult GetTranscript(
        string sessionId,
        HttpContext context,
        InMemoryConversationStore conversationStore)
    {
        var userId = context.User.GetUserId();
        if (userId is null || !conversationStore.ValidateSessionOwner(sessionId, userId))
        {
            return Results.Problem(
                title: "Not found",
                detail: "Session not found",
                statusCode: StatusCodes.Status404NotFound);
        }
        
        var turns = conversationStore.GetTurns(sessionId);
        var transcript = turns.Select(t => new TranscriptTurn(
            t.TurnId,
            t.CreatedAt,
            t.UserTurn.InputText,
            t.BabbiTurn.BabbiText,
            t.BabbiTurn.BabbiLanguage
        )).ToList();
        
        return Results.Ok(new TranscriptResponse(transcript));
    }
}

public record TranscriptTurn(
    string TurnId,
    DateTimeOffset CreatedAt,
    string UserText,
    string BabbiText,
    string BabbiLanguage
);

public record TranscriptResponse(List<TranscriptTurn> Turns);
