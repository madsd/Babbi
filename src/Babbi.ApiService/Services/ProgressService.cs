using Babbi.ApiService.Storage;

namespace Babbi.ApiService.Services;

/// <summary>
/// Service for managing user progress and level advancement.
/// </summary>
public class ProgressService
{
    private readonly ProgressRepository _progressRepo;
    private readonly ILogger<ProgressService> _logger;
    
    // Level advancement rules
    private const int TurnsToAdvanceLevel1 = 10;  // Level 1 → 2: 10 turns
    private const int TurnsToAdvanceLevel2 = 20;  // Level 2 → 3: 20 turns
    private const int TurnsToAdvanceLevel3 = 30;  // Level 3 → 4: 30 turns
    private const int TurnsToAdvanceLevel4 = 50;  // Level 4 → 5: 50 turns
    private const int MaxLevel = 5;
    
    // XP per action
    private const int XpPerTurn = 10;
    private const int XpPerSessionComplete = 50;
    private const int XpBonusForStreak = 25;
    
    public ProgressService(ProgressRepository progressRepo, ILogger<ProgressService> logger)
    {
        _progressRepo = progressRepo;
        _logger = logger;
    }
    
    /// <summary>
    /// Get progress for a user's current language pair.
    /// </summary>
    public async Task<ProgressEntity> GetOrCreateProgressAsync(
        string userId, 
        string nativeLanguage, 
        string targetLanguage, 
        CancellationToken cancellationToken = default)
    {
        var languagePair = $"{nativeLanguage}-{targetLanguage}".ToLowerInvariant();
        return await _progressRepo.GetOrCreateAsync(userId, languagePair, cancellationToken);
    }
    
    /// <summary>
    /// Get all progress for a user.
    /// </summary>
    public async Task<List<ProgressEntity>> GetAllProgressAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _progressRepo.GetByUserAsync(userId, cancellationToken);
    }
    
    /// <summary>
    /// Record a completed turn and check for level advancement.
    /// </summary>
    public async Task<(ProgressEntity Progress, bool LeveledUp)> RecordTurnAsync(
        string userId,
        string nativeLanguage,
        string targetLanguage,
        CancellationToken cancellationToken = default)
    {
        var progress = await GetOrCreateProgressAsync(userId, nativeLanguage, targetLanguage, cancellationToken);
        var previousLevel = progress.Level;
        
        // Update counters
        progress.TotalTurns++;
        progress.TurnsAtLevel++;
        progress.TotalXp += XpPerTurn;
        progress.LastActivityAt = DateTimeOffset.UtcNow;
        
        // Update streak
        UpdateStreak(progress);
        
        // Check for level advancement
        if (ShouldAdvanceLevel(progress))
        {
            progress.Level = Math.Min(progress.Level + 1, MaxLevel);
            progress.TurnsAtLevel = 0;  // Reset turns at new level
            _logger.LogInformation("User {UserId} advanced to level {Level} for {LanguagePair}",
                userId, progress.Level, progress.RowKey);
        }
        
        await _progressRepo.UpsertAsync(progress, cancellationToken);
        
        return (progress, progress.Level > previousLevel);
    }
    
    /// <summary>
    /// Record a completed session.
    /// </summary>
    public async Task<ProgressEntity> RecordSessionCompleteAsync(
        string userId,
        string nativeLanguage,
        string targetLanguage,
        int turnCount,
        CancellationToken cancellationToken = default)
    {
        var progress = await GetOrCreateProgressAsync(userId, nativeLanguage, targetLanguage, cancellationToken);
        
        progress.SessionsCompleted++;
        progress.TotalXp += XpPerSessionComplete;
        progress.LastActivityAt = DateTimeOffset.UtcNow;
        
        // Bonus XP for maintaining streak
        if (progress.CurrentStreak > 0)
        {
            progress.TotalXp += XpBonusForStreak;
        }
        
        await _progressRepo.UpsertAsync(progress, cancellationToken);
        
        _logger.LogInformation("User {UserId} completed session for {LanguagePair}, total sessions: {Count}",
            userId, progress.RowKey, progress.SessionsCompleted);
        
        return progress;
    }
    
    /// <summary>
    /// Get the number of turns required to advance from current level.
    /// </summary>
    public static int GetTurnsToAdvance(int currentLevel)
    {
        return currentLevel switch
        {
            1 => TurnsToAdvanceLevel1,
            2 => TurnsToAdvanceLevel2,
            3 => TurnsToAdvanceLevel3,
            4 => TurnsToAdvanceLevel4,
            _ => int.MaxValue  // Already at max level
        };
    }
    
    /// <summary>
    /// Get progress percentage to next level.
    /// </summary>
    public static double GetProgressToNextLevel(ProgressEntity progress)
    {
        if (progress.Level >= MaxLevel) return 100.0;
        
        var turnsRequired = GetTurnsToAdvance(progress.Level);
        return Math.Min(100.0, (progress.TurnsAtLevel * 100.0) / turnsRequired);
    }
    
    private static bool ShouldAdvanceLevel(ProgressEntity progress)
    {
        if (progress.Level >= MaxLevel) return false;
        
        var turnsRequired = GetTurnsToAdvance(progress.Level);
        return progress.TurnsAtLevel >= turnsRequired;
    }
    
    private static void UpdateStreak(ProgressEntity progress)
    {
        var today = DateTimeOffset.UtcNow.Date;
        var lastActivity = progress.LastActivityAt.Date;
        
        if (lastActivity == today)
        {
            // Same day, no change
            return;
        }
        else if (lastActivity == today.AddDays(-1))
        {
            // Consecutive day, increment streak
            progress.CurrentStreak++;
            progress.LongestStreak = Math.Max(progress.LongestStreak, progress.CurrentStreak);
        }
        else
        {
            // Streak broken, reset to 1
            progress.CurrentStreak = 1;
        }
    }
}
