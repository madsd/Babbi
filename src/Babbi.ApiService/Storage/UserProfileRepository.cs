using Azure;
using Azure.Data.Tables;

namespace Babbi.ApiService.Storage;

/// <summary>
/// Table Storage entity for UserProfile.
/// PartitionKey: "profile"
/// RowKey: userId
/// </summary>
public class UserProfileEntity : ITableEntity
{
    public string PartitionKey { get; set; } = "profile";
    public string RowKey { get; set; } = "";  // userId
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    
    public string DisplayName { get; set; } = "";
    public string NativeLanguage { get; set; } = "en";
    public string TargetLanguage { get; set; } = "";
    public string AvatarId { get; set; } = "babbi";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
}

/// <summary>
/// Repository for UserProfile entities in Table Storage.
/// </summary>
public class UserProfileRepository
{
    private readonly TableClient _tableClient;
    private readonly ILogger<UserProfileRepository> _logger;
    
    public UserProfileRepository(TableStorageClientFactory factory, ILogger<UserProfileRepository> logger)
    {
        _tableClient = factory.GetTableClient(TableNames.UserProfiles);
        _logger = logger;
    }
    
    /// <summary>
    /// Get a user profile by ID.
    /// </summary>
    public async Task<UserProfileEntity?> GetAsync(string userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _tableClient.GetEntityIfExistsAsync<UserProfileEntity>(
                "profile", userId, cancellationToken: cancellationToken);
            
            return response.HasValue ? response.Value : null;
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get user profile {UserId}", userId);
            throw;
        }
    }
    
    /// <summary>
    /// Create or update a user profile.
    /// </summary>
    public async Task<UserProfileEntity> UpsertAsync(UserProfileEntity profile, CancellationToken cancellationToken = default)
    {
        try
        {
            profile.PartitionKey = "profile";
            profile.RowKey = profile.RowKey; // userId
            
            await _tableClient.UpsertEntityAsync(profile, TableUpdateMode.Replace, cancellationToken);
            _logger.LogInformation("Upserted user profile {UserId}", profile.RowKey);
            
            return profile;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upsert user profile {UserId}", profile.RowKey);
            throw;
        }
    }
    
    /// <summary>
    /// Delete a user profile.
    /// </summary>
    public async Task DeleteAsync(string userId, CancellationToken cancellationToken = default)
    {
        try
        {
            await _tableClient.DeleteEntityAsync("profile", userId, cancellationToken: cancellationToken);
            _logger.LogInformation("Deleted user profile {UserId}", userId);
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            // Already deleted
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete user profile {UserId}", userId);
            throw;
        }
    }
    
    /// <summary>
    /// Check if a user exists.
    /// </summary>
    public async Task<bool> ExistsAsync(string userId, CancellationToken cancellationToken = default)
    {
        var profile = await GetAsync(userId, cancellationToken);
        return profile is not null;
    }
}
