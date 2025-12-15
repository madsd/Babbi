using Babbi.ApiService.AppData;
using Babbi.ApiService.Auth;
using Babbi.ApiService.Contracts;
using Babbi.ApiService.Services;

namespace Babbi.ApiService.Endpoints;

/// <summary>
/// Game listing and round endpoints.
/// </summary>
public static class GameEndpoints
{
    public static void MapGameEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/games", GetGames)
            .WithName("GetGames")
            .WithTags("games")
            .Produces<List<Game>>(StatusCodes.Status200OK);
        
        routes.MapGet("/api/games/{gameId}/prompt", GetGamePrompt)
            .WithName("GetGamePrompt")
            .WithTags("games")
            .Produces<GamePromptResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);
        
        routes.MapPost("/api/games/{gameId}/rounds", SubmitGameRound)
            .WithName("SubmitGameRound")
            .WithTags("games")
            .Produces<GameRoundResult>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
    
    private static IResult GetGames(AppDataLoader appData)
    {
        var games = appData.GetGames();
        return Results.Ok(games);
    }
    
    private static IResult GetGamePrompt(
        string gameId,
        HttpContext context,
        AppDataLoader appData,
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
        
        var game = appData.GetGameData(gameId);
        if (game is null)
        {
            return Results.Problem(
                title: "Not found",
                detail: "Game not found",
                statusCode: StatusCodes.Status404NotFound);
        }
        
        // Get user's language settings
        var profile = sessionStore.GetProfile(userId);
        var nativeLanguage = profile?.NativeLanguage ?? "en";
        var targetLanguage = profile?.TargetLanguage ?? "fr";
        
        var prompt = appData.GetRandomPrompt(gameId, nativeLanguage, targetLanguage);
        if (prompt is null)
        {
            return Results.Problem(
                title: "Not found",
                detail: "No prompts available for this language pair",
                statusCode: StatusCodes.Status404NotFound);
        }
        
        return Results.Ok(new GamePromptResponse(
            prompt.PromptId,
            prompt.ImageUrl,
            prompt.NativeWord,
            targetLanguage
        ));
    }
    
    private static async Task<IResult> SubmitGameRound(
        string gameId,
        GameRoundRequest request,
        HttpContext context,
        AppDataLoader appData,
        DemoSessionStore sessionStore,
        GameEvaluationService evaluator,
        ILogger<GameRoundRequest> logger,
        CancellationToken cancellationToken)
    {
        var userId = context.User.GetUserId();
        if (userId is null)
        {
            return Results.Problem(
                title: "Unauthorized",
                detail: "Authentication required",
                statusCode: StatusCodes.Status401Unauthorized);
        }
        
        var game = appData.GetGameData(gameId);
        if (game is null)
        {
            return Results.Problem(
                title: "Not found",
                detail: "Game not found",
                statusCode: StatusCodes.Status404NotFound);
        }
        
        // Get user's language settings
        var profile = sessionStore.GetProfile(userId);
        var nativeLanguage = profile?.NativeLanguage ?? "en";
        var targetLanguage = profile?.TargetLanguage ?? "fr";
        
        // Find the prompt
        var promptData = game.Prompts.FirstOrDefault(p => p.PromptId == request.PromptId);
        if (promptData is null)
        {
            return Results.Problem(
                title: "Not found",
                detail: "Prompt not found",
                statusCode: StatusCodes.Status404NotFound);
        }
        
        var targetWord = promptData.TargetWord.GetValueOrDefault(targetLanguage, "");
        
        // Evaluate the answer
        var result = evaluator.Evaluate(request.UserAnswerText, targetWord, targetLanguage);
        
        logger.LogInformation(
            "Game round submitted: Game={GameId}, Prompt={PromptId}, Correct={IsCorrect}",
            gameId,
            request.PromptId,
            result.IsCorrect);
        
        return Results.Ok(result);
    }
}

/// <summary>
/// Response containing a game prompt.
/// </summary>
public record GamePromptResponse(
    string PromptId,
    string? ImageUrl,
    string NativeWord,
    string TargetLanguage
);
