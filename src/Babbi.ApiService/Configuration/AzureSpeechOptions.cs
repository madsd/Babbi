namespace Babbi.ApiService.Configuration;

/// <summary>
/// Azure AI Speech configuration options.
/// </summary>
public class AzureSpeechOptions
{
    public const string SectionName = "AzureSpeech";
    
    /// <summary>
    /// Azure Speech resource key.
    /// </summary>
    public string? Key { get; set; }
    
    /// <summary>
    /// Azure Speech resource region (e.g., "westus2").
    /// </summary>
    public string? Region { get; set; }
    
    /// <summary>
    /// Returns true if Speech is properly configured.
    /// </summary>
    public bool IsConfigured => !string.IsNullOrWhiteSpace(Key) && !string.IsNullOrWhiteSpace(Region);
}
