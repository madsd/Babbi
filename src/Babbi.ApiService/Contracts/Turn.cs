namespace Babbi.ApiService.Contracts;

/// <summary>
/// User input for a conversation turn.
/// </summary>
public record UserTurn(
    string InputText,
    string? InputLanguage = null,
    bool IsClarifyingQuestion = false,
    double? TranscriptConfidence = null
);

/// <summary>
/// Babbi's response to a user turn.
/// </summary>
public record BabbiTurn(
    string BabbiText,
    string BabbiLanguage,
    Coaching? Coaching = null
);

/// <summary>
/// Coaching feedback for a turn.
/// </summary>
public record Coaching(
    string[]? PronunciationHints = null,
    string[]? SuggestedPhrases = null,
    string? Explanation = null
);
