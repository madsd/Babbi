namespace Babbi.ApiService.Contracts;

/// <summary>
/// Progress for a language pair.
/// </summary>
public record Progress(
    string LanguagePair,
    int Level
);
