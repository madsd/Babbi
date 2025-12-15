using Azure;
using Azure.Data.Tables;

namespace Babbi.ApiService.Storage;

/// <summary>
/// Table Storage entity for ConversationSession.
/// PartitionKey: userId
/// RowKey: sessionId
/// </summary>
public class ConversationSessionEntity : ITableEntity
{
    public string PartitionKey { get; set; } = "";  // userId
    public string RowKey { get; set; } = "";  // sessionId
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    
    public string ScenarioId { get; set; } = "";
    public string Mode { get; set; } = "voice";  // "voice" or "no-mic-demo"
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? EndedAt { get; set; }
    public int TurnCount { get; set; }
    public string? Status { get; set; } = "active";  // "active", "completed", "abandoned"
}

/// <summary>
/// Repository for ConversationSession entities in Table Storage.
/// </summary>
public class ConversationSessionRepository
{
    private readonly TableClient _tableClient;
    private readonly ILogger<ConversationSessionRepository> _logger;
    
    public ConversationSessionRepository(TableStorageClientFactory factory, ILogger<ConversationSessionRepository> logger)
    {
        _tableClient = factory.GetTableClient(TableNames.ConversationSessions);
        _logger = logger;
    }
    
    /// <summary>
    /// Get a session by user ID and session ID.
    /// </summary>
    public async Task<ConversationSessionEntity?> GetAsync(string userId, string sessionId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _tableClient.GetEntityIfExistsAsync<ConversationSessionEntity>(
                userId, sessionId, cancellationToken: cancellationToken);
            
            return response.HasValue ? response.Value : null;
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get session {SessionId} for user {UserId}", sessionId, userId);
            throw;
        }
    }
    
    /// <summary>
    /// Get all sessions for a user (most recent first).
    /// </summary>
    public async Task<List<ConversationSessionEntity>> GetByUserAsync(string userId, int? limit = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _tableClient.QueryAsync<ConversationSessionEntity>(
                filter: $"PartitionKey eq '{userId}'",
                cancellationToken: cancellationToken);
            
            var sessions = new List<ConversationSessionEntity>();
            await foreach (var session in query)
            {
                sessions.Add(session);
                if (limit.HasValue && sessions.Count >= limit.Value)
                    break;
            }
            
            return sessions.OrderByDescending(s => s.StartedAt).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get sessions for user {UserId}", userId);
            throw;
        }
    }
    
    /// <summary>
    /// Create or update a session.
    /// </summary>
    public async Task<ConversationSessionEntity> UpsertAsync(ConversationSessionEntity session, CancellationToken cancellationToken = default)
    {
        try
        {
            await _tableClient.UpsertEntityAsync(session, TableUpdateMode.Replace, cancellationToken);
            _logger.LogInformation("Upserted session {SessionId} for user {UserId}", session.RowKey, session.PartitionKey);
            
            return session;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upsert session {SessionId}", session.RowKey);
            throw;
        }
    }
    
    /// <summary>
    /// Delete a session.
    /// </summary>
    public async Task DeleteAsync(string userId, string sessionId, CancellationToken cancellationToken = default)
    {
        try
        {
            await _tableClient.DeleteEntityAsync(userId, sessionId, cancellationToken: cancellationToken);
            _logger.LogInformation("Deleted session {SessionId}", sessionId);
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            // Already deleted
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete session {SessionId}", sessionId);
            throw;
        }
    }
}
