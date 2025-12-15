using Microsoft.JSInterop;

namespace Babbi.Web.Services;

/// <summary>
/// JS interop service for Azure Speech SDK client-side operations.
/// </summary>
public class SpeechInterop : IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private readonly AzureSpeechService _speechService;
    private readonly ILogger<SpeechInterop> _logger;
    private IJSObjectReference? _speechModule;
    private bool _initialized;
    
    public SpeechInterop(
        IJSRuntime jsRuntime, 
        AzureSpeechService speechService,
        ILogger<SpeechInterop> logger)
    {
        _jsRuntime = jsRuntime;
        _speechService = speechService;
        _logger = logger;
    }
    
    /// <summary>
    /// Whether speech capabilities are available.
    /// </summary>
    public bool IsAvailable => _speechService.IsVoiceModeAvailable;
    
    /// <summary>
    /// Initialize the speech JS module.
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_initialized) return;
        
        if (!_speechService.IsVoiceModeAvailable)
        {
            _logger.LogInformation("Speech service not configured - skipping initialization");
            return;
        }
        
        try
        {
            _speechModule = await _jsRuntime.InvokeAsync<IJSObjectReference>(
                "import", "./speech/speech.js");
            
            var config = _speechService.GetClientConfig();
            if (config is not null)
            {
                await _speechModule.InvokeVoidAsync("initializeSpeech", config.Region, config.AuthToken);
                _initialized = true;
                _logger.LogInformation("Speech module initialized");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize speech module");
        }
    }
    
    /// <summary>
    /// Start speech recognition (speech-to-text).
    /// Returns the recognized text, or null if failed/cancelled.
    /// </summary>
    public async Task<SpeechRecognitionResult?> RecognizeSpeechAsync(string locale, CancellationToken cancellationToken = default)
    {
        if (_speechModule is null || !_initialized)
        {
            _logger.LogWarning("Speech module not initialized");
            return null;
        }
        
        try
        {
            var result = await _speechModule.InvokeAsync<SpeechRecognitionResult?>(
                "recognizeSpeech", cancellationToken, locale);
            return result;
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Speech recognition failed");
            return null;
        }
    }
    
    /// <summary>
    /// Start text-to-speech synthesis.
    /// </summary>
    public async Task<bool> SynthesizeSpeechAsync(string text, string voiceName, CancellationToken cancellationToken = default)
    {
        if (_speechModule is null || !_initialized)
        {
            _logger.LogWarning("Speech module not initialized");
            return false;
        }
        
        try
        {
            await _speechModule.InvokeVoidAsync("synthesizeSpeech", cancellationToken, text, voiceName);
            return true;
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Speech synthesis failed");
            return false;
        }
    }
    
    /// <summary>
    /// Stop any ongoing speech recognition or synthesis.
    /// </summary>
    public async Task StopAsync()
    {
        if (_speechModule is null) return;
        
        try
        {
            await _speechModule.InvokeVoidAsync("stopSpeech");
        }
        catch (JSException ex)
        {
            _logger.LogWarning(ex, "Error stopping speech");
        }
    }
    
    public async ValueTask DisposeAsync()
    {
        if (_speechModule is not null)
        {
            try
            {
                await _speechModule.InvokeVoidAsync("dispose");
            }
            catch { /* Ignore dispose errors */ }
            
            await _speechModule.DisposeAsync();
        }
    }
}

/// <summary>
/// Result from speech recognition.
/// </summary>
public record SpeechRecognitionResult(
    string Text,
    double Confidence,
    bool IsFinal);
