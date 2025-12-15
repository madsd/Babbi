using Azure;
using Azure.Data.Tables;

namespace Babbi.ApiService.Storage;

/// <summary>
/// Table Storage entity for user Progress.
/// PartitionKey: userId
/// RowKey: languagePair (e.g., "en-fr")
/// </summary>
public class ProgressEntity : ITableEntity
{
    public string PartitionKey { get; set; } = "";  // userId
    public string RowKey { get; set; } = "";  // languagePair
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    
    /// <summary>
    /// Current level (1-5).
    /// </summary>
    public int Level { get; set; } = 1;
    
    /// <summary>
    /// Total XP earned for this language pair.
    /// </summary>
    public int TotalXp { get; set; }
    
    /// <summary>
    /// Turns completed at current level.
    /// </summary>
    public int TurnsAtLevel { get; set; }
    
    /// <summary>
    /// Total sessions completed.
    /// </summary>
    public int SessionsCompleted { get; set; }
    
    /// <summary>
    /// Total turns across all sessions.
    /// </summary>
    public int TotalTurns { get; set; }
    
    /// <summary>
    /// Timestamp of last activity.
    /// </summary>
    public DateTimeOffset LastActivityAt { get; set; }
    
    /// <summary>
    /// Current streak (consecutive days).
    /// </summary>
    public int CurrentStreak { get; set; }
    
    /// <summary>
    /// Longest streak achieved.
    /// </summary>
    public int LongestStreak { get; set; }
}

/// <summary>
/// Repository for Progress entities in Table Storage.
/// </summary>
public class ProgressRepository
{
    private readonly TableClient _tableClient;
    private readonly ILogger<ProgressRepository> _logger;
    
    public ProgressRepository(TableStorageClientFactory factory, ILogger<ProgressRepository> logger)
    {
        _tableClient = factory.GetTableClient(TableNames.Progress);
        _logger = logger;
    }
    
    /// <summary>
    /// Get progress for a specific language pair.
    /// </summary>
    public async Task<ProgressEntity?> GetAsync(string userId, string languagePair, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _tableClient.GetEntityIfExistsAsync<ProgressEntity>(
                userId, languagePair, cancellationToken: cancellationToken);
            
            return response.HasValue ? response.Value : null;
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get progress for user {UserId}, language pair {LanguagePair}", userId, languagePair);
            throw;
        }
    }
    
    /// <summary>
    /// Get all progress records for a user.
    /// </summary>
    public async Task<List<ProgressEntity>> GetByUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _tableClient.QueryAsync<ProgressEntity>(
                filter: $"PartitionKey eq '{userId}'",
                cancellationToken: cancellationToken);
            
            var progressList = new List<ProgressEntity>();
            await foreach (var progress in query)
            {
                progressList.Add(progress);
            }
            
            return progressList.OrderByDescending(p => p.LastActivityAt).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get progress for user {UserId}", userId);
            throw;
        }
    }
    
    /// <summary>
    /// Create or update progress.
    /// </summary>
    public async Task<ProgressEntity> UpsertAsync(ProgressEntity progress, CancellationToken cancellationToken = default)
    {
        try
        {
            await _tableClient.UpsertEntityAsync(progress, TableUpdateMode.Replace, cancellationToken);
            _logger.LogInformation("Upserted progress for user {UserId}, language pair {LanguagePair}, level {Level}",
                progress.PartitionKey, progress.RowKey, progress.Level);
            
            return progress;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upsert progress for user {UserId}", progress.PartitionKey);
            throw;
        }
    }
    
    /// <summary>
    /// Get or create progress for a language pair.
    /// </summary>
    public async Task<ProgressEntity> GetOrCreateAsync(string userId, string languagePair, CancellationToken cancellationToken = default)
    {
        var progress = await GetAsync(userId, languagePair, cancellationToken);
        
        if (progress is null)
        {
            progress = new ProgressEntity
            {
                PartitionKey = userId,
                RowKey = languagePair,
                Level = 1,
                TotalXp = 0,
                TurnsAtLevel = 0,
                SessionsCompleted = 0,
                TotalTurns = 0,
                LastActivityAt = DateTimeOffset.UtcNow,
                CurrentStreak = 0,
                LongestStreak = 0
            };
            
            await UpsertAsync(progress, cancellationToken);
        }
        
        return progress;
    }
    
    /// <summary>
    /// Delete progress for a user.
    /// </summary>
    public async Task DeleteAsync(string userId, string languagePair, CancellationToken cancellationToken = default)
    {
        try
        {
            await _tableClient.DeleteEntityAsync(userId, languagePair, cancellationToken: cancellationToken);
            _logger.LogInformation("Deleted progress for user {UserId}, language pair {LanguagePair}", userId, languagePair);
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            // Already deleted
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete progress for user {UserId}", userId);
            throw;
        }
    }
}
