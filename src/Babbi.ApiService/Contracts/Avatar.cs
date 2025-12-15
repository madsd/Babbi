namespace Babbi.ApiService.Contracts;

/// <summary>
/// An avatar persona.
/// </summary>
public record Avatar(
    string AvatarId,
    string Name,
    string Emoji,
    string[] PersonalityTraits,
    string? SystemPromptHint = null,
    bool IsDefault = false
);
