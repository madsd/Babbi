using Azure;
using Azure.Data.Tables;

namespace Babbi.ApiService.Storage;

/// <summary>
/// Table Storage entity for ConversationTurn.
/// PartitionKey: sessionId
/// RowKey: turnId (sortable, e.g., timestamp-based)
/// </summary>
public class ConversationTurnEntity : ITableEntity
{
    public string PartitionKey { get; set; } = "";  // sessionId
    public string RowKey { get; set; } = "";  // turnId
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    
    public string UserId { get; set; } = "";
    public int TurnNumber { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    
    // User input
    public string UserText { get; set; } = "";
    public string? UserLanguage { get; set; }
    public double? TranscriptConfidence { get; set; }
    public bool IsClarifyingQuestion { get; set; }
    
    // Babbi response
    public string BabbiText { get; set; } = "";
    public string BabbiLanguage { get; set; } = "";
    
    // Coaching (serialized as JSON)
    public string? CoachingJson { get; set; }
}

/// <summary>
/// Repository for ConversationTurn entities in Table Storage.
/// </summary>
public class ConversationTurnRepository
{
    private readonly TableClient _tableClient;
    private readonly ILogger<ConversationTurnRepository> _logger;
    
    public ConversationTurnRepository(TableStorageClientFactory factory, ILogger<ConversationTurnRepository> logger)
    {
        _tableClient = factory.GetTableClient(TableNames.ConversationTurns);
        _logger = logger;
    }
    
    /// <summary>
    /// Get a specific turn.
    /// </summary>
    public async Task<ConversationTurnEntity?> GetAsync(string sessionId, string turnId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _tableClient.GetEntityIfExistsAsync<ConversationTurnEntity>(
                sessionId, turnId, cancellationToken: cancellationToken);
            
            return response.HasValue ? response.Value : null;
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get turn {TurnId} for session {SessionId}", turnId, sessionId);
            throw;
        }
    }
    
    /// <summary>
    /// Get all turns for a session (in order).
    /// </summary>
    public async Task<List<ConversationTurnEntity>> GetBySessionAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _tableClient.QueryAsync<ConversationTurnEntity>(
                filter: $"PartitionKey eq '{sessionId}'",
                cancellationToken: cancellationToken);
            
            var turns = new List<ConversationTurnEntity>();
            await foreach (var turn in query)
            {
                turns.Add(turn);
            }
            
            return turns.OrderBy(t => t.TurnNumber).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get turns for session {SessionId}", sessionId);
            throw;
        }
    }
    
    /// <summary>
    /// Get the latest turn for a session.
    /// </summary>
    public async Task<ConversationTurnEntity?> GetLatestAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        var turns = await GetBySessionAsync(sessionId, cancellationToken);
        return turns.LastOrDefault();
    }
    
    /// <summary>
    /// Get the turn count for a session.
    /// </summary>
    public async Task<int> CountAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        var turns = await GetBySessionAsync(sessionId, cancellationToken);
        return turns.Count;
    }
    
    /// <summary>
    /// Add a new turn.
    /// </summary>
    public async Task<ConversationTurnEntity> AddAsync(ConversationTurnEntity turn, CancellationToken cancellationToken = default)
    {
        try
        {
            // Generate sortable turn ID based on turn number
            turn.RowKey = $"{turn.TurnNumber:D6}_{Guid.NewGuid():N}";
            
            await _tableClient.AddEntityAsync(turn, cancellationToken);
            _logger.LogInformation("Added turn {TurnId} to session {SessionId}", turn.RowKey, turn.PartitionKey);
            
            return turn;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add turn to session {SessionId}", turn.PartitionKey);
            throw;
        }
    }
    
    /// <summary>
    /// Delete all turns for a session.
    /// </summary>
    public async Task DeleteBySessionAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        try
        {
            var turns = await GetBySessionAsync(sessionId, cancellationToken);
            
            foreach (var turn in turns)
            {
                await _tableClient.DeleteEntityAsync(turn.PartitionKey, turn.RowKey, cancellationToken: cancellationToken);
            }
            
            _logger.LogInformation("Deleted {Count} turns for session {SessionId}", turns.Count, sessionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete turns for session {SessionId}", sessionId);
            throw;
        }
    }
}
