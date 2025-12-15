using Babbi.ApiService.AppData;
using Babbi.ApiService.Auth;
using Babbi.ApiService.Contracts;
using Babbi.ApiService.Services;
using Babbi.ApiService.Storage;

namespace Babbi.ApiService.Endpoints;

/// <summary>
/// Scenario listing endpoint.
/// </summary>
public static class ScenarioEndpoints
{
    public static void MapScenarioEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/scenarios", GetScenarios)
            .WithName("GetScenarios")
            .WithTags("scenarios")
            .Produces<List<Scenario>>(StatusCodes.Status200OK);
    }
    
    private static async Task<IResult> GetScenarios(
        HttpContext context,
        AppDataLoader appData,
        DemoSessionStore sessionStore,
        ProgressRepository progressRepo,
        int? level = null,
        CancellationToken cancellationToken = default)
    {
        var userId = context.User.GetUserId();
        string? languagePair = null;
        int userLevel = 1;  // Default level
        
        // If authenticated, filter by user's language pair and level
        if (userId is not null)
        {
            var profile = sessionStore.GetProfile(userId);
            if (profile is not null)
            {
                languagePair = $"{profile.NativeLanguage}-{profile.TargetLanguage}";
                
                // Get user's progress to determine their level
                var progress = await progressRepo.GetAsync(userId, languagePair.ToLowerInvariant(), cancellationToken);
                if (progress is not null)
                {
                    userLevel = progress.Level;
                }
            }
        }
        
        // Use provided level or user's level for filtering
        var effectiveLevel = level ?? userLevel;
        
        var scenarios = appData.GetScenarios(languagePair, effectiveLevel);
        
        // Also return scenarios that are within user's level range
        // (minLevel <= userLevel)
        var filteredScenarios = scenarios
            .Where(s => s.MinLevel <= userLevel)
            .ToList();
        
        return Results.Ok(filteredScenarios);
    }
}
