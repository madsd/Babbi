using System.Collections.Concurrent;
using Babbi.ApiService.Contracts;

namespace Babbi.ApiService.Auth;

/// <summary>
/// In-memory demo session store for Phase 0.
/// Replaced by Entra ID authentication in Phase 1+.
/// </summary>
public class DemoSessionStore
{
    private readonly ConcurrentDictionary<string, DemoSession> _sessions = new();
    private readonly ConcurrentDictionary<string, UserProfile> _profiles = new();
    
    /// <summary>
    /// Creates a new demo session and returns the session token.
    /// </summary>
    public (string Token, UserProfile Profile) CreateSession(string displayName)
    {
        var userId = Guid.NewGuid().ToString("N")[..12];
        var token = Guid.NewGuid().ToString("N");
        
        var profile = new UserProfile(
            UserId: userId,
            DisplayName: displayName,
            NativeLanguage: "en",
            TargetLanguage: "fr",
            AvatarId: "babbi"
        );
        
        var session = new DemoSession(token, userId, DateTimeOffset.UtcNow);
        
        _sessions[token] = session;
        _profiles[userId] = profile;
        
        return (token, profile);
    }
    
    /// <summary>
    /// Validates a session token and returns the user ID if valid.
    /// </summary>
    public string? ValidateToken(string token)
    {
        if (_sessions.TryGetValue(token, out var session))
        {
            // Sessions expire after 24 hours
            if (DateTimeOffset.UtcNow - session.CreatedAt < TimeSpan.FromHours(24))
            {
                return session.UserId;
            }
            
            // Expired - remove it
            _sessions.TryRemove(token, out _);
        }
        
        return null;
    }
    
    /// <summary>
    /// Gets a user profile by user ID.
    /// </summary>
    public UserProfile? GetProfile(string userId)
    {
        return _profiles.TryGetValue(userId, out var profile) ? profile : null;
    }
    
    /// <summary>
    /// Updates a user profile.
    /// </summary>
    public UserProfile? UpdateProfile(string userId, UserProfileUpdate update)
    {
        if (!_profiles.TryGetValue(userId, out var existing))
        {
            return null;
        }
        
        var updated = existing with
        {
            NativeLanguage = update.NativeLanguage ?? existing.NativeLanguage,
            TargetLanguage = update.TargetLanguage ?? existing.TargetLanguage,
            AvatarId = update.AvatarId ?? existing.AvatarId
        };
        
        _profiles[userId] = updated;
        return updated;
    }
    
    private record DemoSession(string Token, string UserId, DateTimeOffset CreatedAt);
}
