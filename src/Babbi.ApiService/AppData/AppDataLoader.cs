using System.Text.Json;
using Babbi.ApiService.Contracts;

namespace Babbi.ApiService.AppData;

/// <summary>
/// Loads static application data (avatars, scenarios, games) from embedded JSON files.
/// </summary>
public class AppDataLoader
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<AppDataLoader> _logger;
    
    private List<Avatar>? _avatars;
    private List<ScenarioData>? _scenarios;
    private List<GameData>? _games;
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };
    
    public AppDataLoader(IWebHostEnvironment environment, ILogger<AppDataLoader> logger)
    {
        _environment = environment;
        _logger = logger;
    }
    
    /// <summary>
    /// Gets all available avatars.
    /// </summary>
    public IReadOnlyList<Avatar> GetAvatars()
    {
        if (_avatars is null)
        {
            _avatars = LoadJsonFile<List<Avatar>>("avatars.json") ?? new List<Avatar>();
            _logger.LogInformation("Loaded {Count} avatars", _avatars.Count);
        }
        return _avatars;
    }
    
    /// <summary>
    /// Gets the default avatar.
    /// </summary>
    public Avatar? GetDefaultAvatar()
    {
        return GetAvatars().FirstOrDefault(a => a.IsDefault) ?? GetAvatars().FirstOrDefault();
    }
    
    /// <summary>
    /// Gets an avatar by ID.
    /// </summary>
    public Avatar? GetAvatar(string avatarId)
    {
        return GetAvatars().FirstOrDefault(a => a.AvatarId == avatarId);
    }
    
    /// <summary>
    /// Gets all scenarios, optionally filtered by language pair and level.
    /// </summary>
    public IReadOnlyList<Scenario> GetScenarios(string? languagePair = null, int? level = null)
    {
        if (_scenarios is null)
        {
            _scenarios = LoadJsonFile<List<ScenarioData>>("scenarios.json") ?? new List<ScenarioData>();
            _logger.LogInformation("Loaded {Count} scenarios", _scenarios.Count);
        }
        
        var filtered = _scenarios.AsEnumerable();
        
        if (languagePair is not null)
        {
            filtered = filtered.Where(s => s.LanguagePairSupport?.Contains(languagePair) == true);
        }
        
        if (level.HasValue)
        {
            filtered = filtered.Where(s => level >= s.MinLevel && level <= s.MaxLevel);
        }
        
        return filtered.Select(s => new Scenario(s.ScenarioId, s.Title, s.Description, s.MinLevel, s.MaxLevel)).ToList();
    }
    
    /// <summary>
    /// Gets a scenario by ID.
    /// </summary>
    public Scenario? GetScenario(string scenarioId)
    {
        return GetScenarios().FirstOrDefault(s => s.ScenarioId == scenarioId);
    }
    
    /// <summary>
    /// Gets all available games.
    /// </summary>
    public IReadOnlyList<Game> GetGames()
    {
        EnsureGamesLoaded();
        return _games!.Select(g => new Game(g.GameId, g.Title, g.Description)).ToList();
    }
    
    /// <summary>
    /// Gets a game by ID with full prompt data.
    /// </summary>
    public GameData? GetGameData(string gameId)
    {
        EnsureGamesLoaded();
        return _games!.FirstOrDefault(g => g.GameId == gameId);
    }
    
    /// <summary>
    /// Gets a random prompt from a game for the specified language pair.
    /// </summary>
    public GamePrompt? GetRandomPrompt(string gameId, string nativeLanguage, string targetLanguage)
    {
        var game = GetGameData(gameId);
        if (game?.Prompts is null || game.Prompts.Count == 0) return null;
        
        var prompt = game.Prompts[Random.Shared.Next(game.Prompts.Count)];
        
        // Get the words for the languages
        var nativeWord = prompt.NativeWord.GetValueOrDefault(nativeLanguage, prompt.NativeWord.GetValueOrDefault("en", ""));
        var targetWord = prompt.TargetWord.GetValueOrDefault(targetLanguage, "");
        
        return new GamePrompt(
            prompt.PromptId,
            prompt.ImageUrl,
            nativeWord,
            targetWord
        );
    }
    
    private void EnsureGamesLoaded()
    {
        if (_games is null)
        {
            _games = LoadJsonFile<List<GameData>>("games.json") ?? new List<GameData>();
            _logger.LogInformation("Loaded {Count} games", _games.Count);
        }
    }
    
    private T? LoadJsonFile<T>(string fileName)
    {
        var path = Path.Combine(_environment.ContentRootPath, "AppData", fileName);
        
        if (!File.Exists(path))
        {
            _logger.LogWarning("App data file not found: {Path}", path);
            return default;
        }
        
        try
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load app data from {Path}", path);
            return default;
        }
    }
    
    /// <summary>
    /// Internal scenario data model with language pair support.
    /// </summary>
    private record ScenarioData(
        string ScenarioId,
        string Title,
        string? Description,
        int MinLevel,
        int MaxLevel,
        string[]? LanguagePairSupport
    );
}

/// <summary>
/// Game data model with prompts.
/// </summary>
public record GameData(
    string GameId,
    string Title,
    string? Description,
    List<GamePromptData> Prompts
);

/// <summary>
/// Game prompt data from JSON with multilingual words.
/// </summary>
public record GamePromptData(
    string PromptId,
    string? ImageUrl,
    Dictionary<string, string> NativeWord,
    Dictionary<string, string> TargetWord
);

/// <summary>
/// Resolved game prompt for a specific language pair.
/// </summary>
public record GamePrompt(
    string PromptId,
    string? ImageUrl,
    string NativeWord,
    string TargetWord
);
