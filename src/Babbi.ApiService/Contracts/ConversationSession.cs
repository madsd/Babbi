namespace Babbi.ApiService.Contracts;

/// <summary>
/// A conversation session.
/// </summary>
public record ConversationSession(
    string SessionId,
    string ScenarioId,
    DateTimeOffset StartedAt,
    string Mode
);

/// <summary>
/// Request to create a new conversation session.
/// </summary>
public record CreateSessionRequest(
    string ScenarioId,
    string Mode = "voice"
);
