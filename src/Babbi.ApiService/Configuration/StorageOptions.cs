namespace Babbi.ApiService.Configuration;

/// <summary>
/// Azure Storage configuration options.
/// </summary>
public class StorageOptions
{
    public const string SectionName = "Storage";
    
    /// <summary>
    /// Connection string for Azure Storage (Tables/Blobs).
    /// Use "UseDevelopmentStorage=true" for Azurite.
    /// </summary>
    public string? ConnectionString { get; set; }
}
