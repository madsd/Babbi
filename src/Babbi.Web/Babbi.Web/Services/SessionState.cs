namespace Babbi.Web.Services;

/// <summary>
/// Manages session state for the Blazor app.
/// </summary>
public class SessionState
{
    private string? _token;
    private UserProfile? _profile;
    
    public event Action? OnChange;
    
    public string? Token
    {
        get => _token;
        set
        {
            _token = value;
            NotifyStateChanged();
        }
    }
    
    public UserProfile? Profile
    {
        get => _profile;
        set
        {
            _profile = value;
            NotifyStateChanged();
        }
    }
    
    public bool IsAuthenticated => !string.IsNullOrEmpty(Token) && Profile is not null;
    
    public string LanguagePair => Profile is not null 
        ? $"{Profile.NativeLanguage}-{Profile.TargetLanguage}" 
        : "en-fr";
    
    public void Clear()
    {
        _token = null;
        _profile = null;
        NotifyStateChanged();
    }
    
    private void NotifyStateChanged() => OnChange?.Invoke();
}
