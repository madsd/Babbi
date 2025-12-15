namespace Babbi.ApiService.Contracts;

/// <summary>
/// A conversation scenario definition.
/// </summary>
public record Scenario(
    string ScenarioId,
    string Title,
    string? Description,
    int MinLevel,
    int MaxLevel
);
