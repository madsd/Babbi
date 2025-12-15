using System.Net.Http.Json;

namespace Babbi.Web.Services;

/// <summary>
/// HTTP client wrapper for the Babbi API.
/// </summary>
public class BabbiApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BabbiApiClient> _logger;
    private readonly SessionState _sessionState;
    
    private const string AuthHeader = "X-Demo-Token";
    
    public BabbiApiClient(HttpClient httpClient, ILogger<BabbiApiClient> logger, SessionState sessionState)
    {
        _httpClient = httpClient;
        _logger = logger;
        _sessionState = sessionState;
    }
    
    private void SetAuthHeader()
    {
        _httpClient.DefaultRequestHeaders.Remove(AuthHeader);
        if (!string.IsNullOrEmpty(_sessionState.Token))
        {
            _httpClient.DefaultRequestHeaders.Add(AuthHeader, _sessionState.Token);
        }
    }
    
    /// <summary>
    /// Check API health.
    /// </summary>
    public async Task<bool> CheckHealthAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/health", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Health check failed");
            return false;
        }
    }
    
    /// <summary>
    /// Demo login - creates a demo session identity.
    /// </summary>
    public async Task<DemoLoginResponse?> DemoLoginAsync(string displayName, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/demo-login", new { displayName }, cancellationToken);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<DemoLoginResponse>(cancellationToken);
            
            if (result is not null)
            {
                _sessionState.Token = result.Token;
                _sessionState.Profile = result.Profile;
            }
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Demo login failed");
            return null;
        }
    }
    
    /// <summary>
    /// Get current user profile.
    /// </summary>
    public async Task<UserProfile?> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            return await _httpClient.GetFromJsonAsync<UserProfile>("/api/profile", cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get profile failed");
            return null;
        }
    }
    
    /// <summary>
    /// Update user profile.
    /// </summary>
    public async Task<UserProfile?> UpdateProfileAsync(UserProfileUpdate update, CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            var response = await _httpClient.PutAsJsonAsync("/api/profile", update, cancellationToken);
            response.EnsureSuccessStatusCode();
            var profile = await response.Content.ReadFromJsonAsync<UserProfile>(cancellationToken);
            if (profile is not null)
            {
                _sessionState.Profile = profile;
            }
            return profile;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update profile failed");
            return null;
        }
    }
    
    /// <summary>
    /// Get available scenarios.
    /// </summary>
    public async Task<List<Scenario>> GetScenariosAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            return await _httpClient.GetFromJsonAsync<List<Scenario>>("/api/scenarios", cancellationToken) ?? new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get scenarios failed");
            return new();
        }
    }
    
    /// <summary>
    /// Get available avatars.
    /// </summary>
    public async Task<List<Avatar>> GetAvatarsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            return await _httpClient.GetFromJsonAsync<List<Avatar>>("/api/avatars", cancellationToken) ?? new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get avatars failed");
            return new();
        }
    }
    
    /// <summary>
    /// Create a new conversation session.
    /// </summary>
    public async Task<ConversationSession?> CreateSessionAsync(string scenarioId, string mode = "voice", CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            var response = await _httpClient.PostAsJsonAsync("/api/sessions", new { scenarioId, mode }, cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ConversationSession>(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create session failed");
            return null;
        }
    }
    
    /// <summary>
    /// Submit a turn and get Babbi's response.
    /// </summary>
    public async Task<BabbiTurn?> SubmitTurnAsync(string sessionId, UserTurn turn, CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            var response = await _httpClient.PostAsJsonAsync($"/api/sessions/{sessionId}/turns", turn, cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<BabbiTurn>(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Submit turn failed");
            return null;
        }
    }
    
    /// <summary>
    /// Get transcript for a session.
    /// </summary>
    public async Task<TranscriptResponse?> GetTranscriptAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            return await _httpClient.GetFromJsonAsync<TranscriptResponse>($"/api/sessions/{sessionId}/transcript", cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get transcript failed");
            return null;
        }
    }
    
    /// <summary>
    /// Get user progress.
    /// </summary>
    public async Task<List<Progress>> GetProgressAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            return await _httpClient.GetFromJsonAsync<List<Progress>>("/api/progress", cancellationToken) ?? new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get progress failed");
            return new();
        }
    }
    
    /// <summary>
    /// Get available games.
    /// </summary>
    public async Task<List<Game>> GetGamesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            return await _httpClient.GetFromJsonAsync<List<Game>>("/api/games", cancellationToken) ?? new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get games failed");
            return new();
        }
    }
    
    /// <summary>
    /// Get a game prompt.
    /// </summary>
    public async Task<GamePrompt?> GetGamePromptAsync(string gameId, CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            return await _httpClient.GetFromJsonAsync<GamePrompt>($"/api/games/{gameId}/prompt", cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get game prompt failed");
            return null;
        }
    }
    
    /// <summary>
    /// Play a game round.
    /// </summary>
    public async Task<GameRoundResult?> PlayGameRoundAsync(string gameId, GameRoundRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            SetAuthHeader();
            var response = await _httpClient.PostAsJsonAsync($"/api/games/{gameId}/rounds", request, cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<GameRoundResult>(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Play game round failed");
            return null;
        }
    }
}

// DTOs matching the API contracts
public record DemoLoginResponse(string Token, UserProfile Profile);
public record UserProfile(string UserId, string DisplayName, string NativeLanguage, string TargetLanguage, string AvatarId);
public record UserProfileUpdate(string? NativeLanguage = null, string? TargetLanguage = null, string? AvatarId = null);
public record Avatar(string AvatarId, string Name, string Emoji, string[] PersonalityTraits, string? SystemPromptHint = null, bool IsDefault = false);
public record Scenario(string ScenarioId, string Title, string? Description, int MinLevel, int MaxLevel);
public record ConversationSession(string SessionId, string ScenarioId, DateTimeOffset StartedAt, string Mode);
public record UserTurn(string InputText, string? InputLanguage = null, bool IsClarifyingQuestion = false, double? TranscriptConfidence = null);
public record BabbiTurn(string BabbiText, string BabbiLanguage, Coaching? Coaching = null);
public record Coaching(string[]? PronunciationHints = null, string[]? SuggestedPhrases = null, string? Explanation = null);
public record Progress(
    string LanguagePair, 
    int Level, 
    int TotalXp = 0, 
    int TurnsAtLevel = 0,
    int TurnsToNextLevel = 10,
    double ProgressPercent = 0,
    int SessionsCompleted = 0,
    int TotalTurns = 0,
    int CurrentStreak = 0,
    int LongestStreak = 0);
public record Game(string GameId, string Title, string? Description = null);
public record GamePrompt(string PromptId, string? ImageUrl, string NativeWord, string TargetLanguage);
public record GameRoundRequest(string PromptId, string UserAnswerText, string? UserAnswerLanguage = null);
public record GameRoundResult(bool IsCorrect, string CorrectAnswerText, string FeedbackText);
public record TranscriptTurn(string TurnId, DateTimeOffset CreatedAt, string UserText, string BabbiText, string BabbiLanguage);
public record TranscriptResponse(List<TranscriptTurn> Turns);
