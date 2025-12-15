namespace Babbi.ApiService.Contracts;

/// <summary>
/// User profile with language preferences and avatar selection.
/// </summary>
public record UserProfile(
    string UserId,
    string DisplayName,
    string NativeLanguage,
    string TargetLanguage,
    string AvatarId
);

/// <summary>
/// Request to update user profile.
/// </summary>
public record UserProfileUpdate(
    string? NativeLanguage = null,
    string? TargetLanguage = null,
    string? AvatarId = null
);

/// <summary>
/// Demo login request.
/// </summary>
public record DemoLoginRequest(string DisplayName);
