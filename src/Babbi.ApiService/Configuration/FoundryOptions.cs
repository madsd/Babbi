namespace Babbi.ApiService.Configuration;

/// <summary>
/// Microsoft Foundry (LLM) configuration options.
/// </summary>
public class FoundryOptions
{
    public const string SectionName = "Foundry";
    
    /// <summary>
    /// Foundry project endpoint URL.
    /// </summary>
    public string? ProjectEndpoint { get; set; }
    
    /// <summary>
    /// Name of the deployed model (e.g., "gpt-4o-mini").
    /// </summary>
    public string? ModelDeployment { get; set; }
    
    /// <summary>
    /// Returns true if Foundry is properly configured.
    /// </summary>
    public bool IsConfigured => !string.IsNullOrWhiteSpace(ProjectEndpoint) && !string.IsNullOrWhiteSpace(ModelDeployment);
}
