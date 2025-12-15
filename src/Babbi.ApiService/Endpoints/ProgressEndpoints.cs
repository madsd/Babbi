using Babbi.ApiService.Auth;
using Babbi.ApiService.Services;
using Babbi.ApiService.Storage;

namespace Babbi.ApiService.Endpoints;

/// <summary>
/// Endpoints for user progress tracking.
/// </summary>
public static class ProgressEndpoints
{
    public static void MapProgressEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/progress")
            .WithTags("Progress")
            .RequireAuthorization();
        
        group.MapGet("/", GetProgress)
            .WithName("GetProgress")
            .WithSummary("Get all progress for the current user")
            .Produces<ProgressResponse[]>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);
        
        group.MapGet("/{languagePair}", GetProgressByLanguage)
            .WithName("GetProgressByLanguage")
            .WithSummary("Get progress for a specific language pair")
            .Produces<ProgressResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound);
    }
    
    private static async Task<IResult> GetProgress(
        HttpContext context,
        ProgressService progressService,
        CancellationToken cancellationToken)
    {
        var userId = context.User.GetUserId();
        if (userId is null) return Results.Unauthorized();
        
        var progressList = await progressService.GetAllProgressAsync(userId, cancellationToken);
        
        var response = progressList.Select(p => new ProgressResponse(
            LanguagePair: p.RowKey,
            Level: p.Level,
            TotalXp: p.TotalXp,
            TurnsAtLevel: p.TurnsAtLevel,
            TurnsToNextLevel: ProgressService.GetTurnsToAdvance(p.Level) - p.TurnsAtLevel,
            ProgressPercent: ProgressService.GetProgressToNextLevel(p),
            SessionsCompleted: p.SessionsCompleted,
            TotalTurns: p.TotalTurns,
            CurrentStreak: p.CurrentStreak,
            LongestStreak: p.LongestStreak,
            LastActivityAt: p.LastActivityAt
        )).ToArray();
        
        return Results.Ok(response);
    }
    
    private static async Task<IResult> GetProgressByLanguage(
        string languagePair,
        HttpContext context,
        ProgressRepository progressRepo,
        CancellationToken cancellationToken)
    {
        var userId = context.User.GetUserId();
        if (userId is null) return Results.Unauthorized();
        
        var progress = await progressRepo.GetAsync(userId, languagePair.ToLowerInvariant(), cancellationToken);
        
        if (progress is null)
        {
            return Results.NotFound(new { message = $"No progress found for language pair '{languagePair}'" });
        }
        
        var response = new ProgressResponse(
            LanguagePair: progress.RowKey,
            Level: progress.Level,
            TotalXp: progress.TotalXp,
            TurnsAtLevel: progress.TurnsAtLevel,
            TurnsToNextLevel: ProgressService.GetTurnsToAdvance(progress.Level) - progress.TurnsAtLevel,
            ProgressPercent: ProgressService.GetProgressToNextLevel(progress),
            SessionsCompleted: progress.SessionsCompleted,
            TotalTurns: progress.TotalTurns,
            CurrentStreak: progress.CurrentStreak,
            LongestStreak: progress.LongestStreak,
            LastActivityAt: progress.LastActivityAt
        );
        
        return Results.Ok(response);
    }
}

/// <summary>
/// Progress response DTO.
/// </summary>
public record ProgressResponse(
    string LanguagePair,
    int Level,
    int TotalXp,
    int TurnsAtLevel,
    int TurnsToNextLevel,
    double ProgressPercent,
    int SessionsCompleted,
    int TotalTurns,
    int CurrentStreak,
    int LongestStreak,
    DateTimeOffset LastActivityAt);
