using Microsoft.Extensions.Options;

namespace Babbi.Web.Services;

/// <summary>
/// Configuration options for Azure Speech service.
/// </summary>
public class AzureSpeechOptions
{
    public const string SectionName = "AzureSpeech";
    
    /// <summary>
    /// Azure Speech resource key. Required for voice mode.
    /// </summary>
    public string? Key { get; set; }
    
    /// <summary>
    /// Azure Speech resource region (e.g., "westus2").
    /// </summary>
    public string? Region { get; set; }
    
    /// <summary>
    /// Whether Speech SDK is properly configured.
    /// </summary>
    public bool IsConfigured => !string.IsNullOrEmpty(Key) && !string.IsNullOrEmpty(Region);
}

/// <summary>
/// Service for Azure Speech SDK integration.
/// Provides speech-to-text (STT) and text-to-speech (TTS) capabilities.
/// </summary>
public class AzureSpeechService
{
    private readonly AzureSpeechOptions _options;
    private readonly ILogger<AzureSpeechService> _logger;
    
    public AzureSpeechService(IOptions<AzureSpeechOptions> options, ILogger<AzureSpeechService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }
    
    /// <summary>
    /// Whether voice mode is available (Speech SDK configured).
    /// </summary>
    public bool IsVoiceModeAvailable => _options.IsConfigured;
    
    /// <summary>
    /// Get Speech SDK configuration for client-side JS interop.
    /// Returns null if not configured.
    /// </summary>
    public SpeechConfig? GetClientConfig()
    {
        if (!_options.IsConfigured)
        {
            _logger.LogDebug("Azure Speech not configured - voice mode disabled");
            return null;
        }
        
        return new SpeechConfig(_options.Region!, GetAuthToken());
    }
    
    /// <summary>
    /// Get an auth token for client-side Speech SDK.
    /// In production, this would fetch a short-lived token from Azure.
    /// For Phase 0, we just pass the key directly (not recommended for production).
    /// </summary>
    private string GetAuthToken()
    {
        // Phase 0: Return key directly (for demo only)
        // In production, call Azure to get a 10-minute token
        return _options.Key!;
    }
    
    /// <summary>
    /// Get voice name for TTS based on target language.
    /// Uses Azure DragonHD multilingual voices for natural-sounding speech.
    /// </summary>
    public string GetVoiceName(string targetLanguage)
    {
        // DragonHD multilingual voices - high quality and natural sounding
        // Ava (female) and Andrew (male) support multiple languages natively
        return targetLanguage.ToLowerInvariant() switch
        {
            "fr" or "fr-fr" => "en-US-AvaMultilingualNeural",  // Ava speaks French naturally
            "es" or "es-es" or "es-mx" => "en-US-AndrewMultilingualNeural",  // Andrew speaks Spanish naturally
            _ => "en-US-AvaMultilingualNeural"  // Default to Ava
        };
    }
    
    /// <summary>
    /// Get locale for STT based on user's target language.
    /// </summary>
    public string GetSttLocale(string targetLanguage)
    {
        return targetLanguage.ToLowerInvariant() switch
        {
            "fr" or "fr-fr" => "fr-FR",
            "es" or "es-es" => "es-ES",
            "es-mx" => "es-MX",
            _ => "en-US"
        };
    }
}

/// <summary>
/// Configuration to pass to client-side Speech SDK.
/// </summary>
public record SpeechConfig(string Region, string AuthToken);
