using System.Collections.Concurrent;
using Babbi.ApiService.Contracts;

namespace Babbi.ApiService.Services;

/// <summary>
/// In-memory conversation storage for Phase 0.
/// Replaced by Table Storage in Phase 1.
/// </summary>
public class InMemoryConversationStore
{
    private readonly ConcurrentDictionary<string, SessionData> _sessions = new();
    private readonly ConcurrentDictionary<string, List<TurnData>> _turns = new();
    
    /// <summary>
    /// Creates a new conversation session.
    /// </summary>
    public ConversationSession CreateSession(string userId, string scenarioId, string mode)
    {
        var sessionId = Guid.NewGuid().ToString("N")[..12];
        var session = new ConversationSession(
            SessionId: sessionId,
            ScenarioId: scenarioId,
            StartedAt: DateTimeOffset.UtcNow,
            Mode: mode
        );
        
        _sessions[sessionId] = new SessionData(session, userId);
        _turns[sessionId] = new List<TurnData>();
        
        return session;
    }
    
    /// <summary>
    /// Gets a session by ID.
    /// </summary>
    public ConversationSession? GetSession(string sessionId)
    {
        return _sessions.TryGetValue(sessionId, out var data) ? data.Session : null;
    }
    
    /// <summary>
    /// Validates that a session belongs to a user.
    /// </summary>
    public bool ValidateSessionOwner(string sessionId, string userId)
    {
        return _sessions.TryGetValue(sessionId, out var data) && data.UserId == userId;
    }
    
    /// <summary>
    /// Adds a turn to a session.
    /// </summary>
    public void AddTurn(string sessionId, UserTurn userTurn, BabbiTurn babbiTurn)
    {
        if (_turns.TryGetValue(sessionId, out var turns))
        {
            turns.Add(new TurnData(
                TurnId: Guid.NewGuid().ToString("N")[..8],
                CreatedAt: DateTimeOffset.UtcNow,
                UserTurn: userTurn,
                BabbiTurn: babbiTurn
            ));
        }
    }
    
    /// <summary>
    /// Gets all turns for a session.
    /// </summary>
    public IReadOnlyList<TurnData> GetTurns(string sessionId)
    {
        return _turns.TryGetValue(sessionId, out var turns) 
            ? turns.AsReadOnly() 
            : Array.Empty<TurnData>();
    }
    
    private record SessionData(ConversationSession Session, string UserId);
    
    public record TurnData(
        string TurnId, 
        DateTimeOffset CreatedAt, 
        UserTurn UserTurn, 
        BabbiTurn BabbiTurn
    );
}
