namespace Babbi.ApiService.Contracts;

/// <summary>
/// A mini-game definition.
/// </summary>
public record Game(
    string GameId,
    string Title,
    string? Description = null
);

/// <summary>
/// Request to play a game round.
/// </summary>
public record GameRoundRequest(
    string PromptId,
    string UserAnswerText,
    string? UserAnswerLanguage = null
);

/// <summary>
/// Result of a game round.
/// </summary>
public record GameRoundResult(
    bool IsCorrect,
    string CorrectAnswerText,
    string FeedbackText
);
