using Azure.Data.Tables;
using Babbi.ApiService.Configuration;
using Microsoft.Extensions.Options;

namespace Babbi.ApiService.Storage;

/// <summary>
/// Factory for creating Azure Table Storage clients.
/// </summary>
public class TableStorageClientFactory
{
    private readonly TableServiceClient _serviceClient;
    
    public TableStorageClientFactory(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Storage");
        
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Azure Storage connection string is not configured. " +
                "Set 'ConnectionStrings__Storage' environment variable or configure in appsettings. " +
                "For local development with Azurite, use 'UseDevelopmentStorage=true'.");
        }
        
        _serviceClient = new TableServiceClient(connectionString);
    }
    
    /// <summary>
    /// Gets a TableClient for the specified table, creating the table if it doesn't exist.
    /// </summary>
    public async Task<TableClient> GetTableClientAsync(string tableName, CancellationToken cancellationToken = default)
    {
        var tableClient = _serviceClient.GetTableClient(tableName);
        await tableClient.CreateIfNotExistsAsync(cancellationToken);
        return tableClient;
    }
    
    /// <summary>
    /// Gets a TableClient for the specified table synchronously.
    /// Prefer the async version when possible.
    /// </summary>
    public TableClient GetTableClient(string tableName)
    {
        var tableClient = _serviceClient.GetTableClient(tableName);
        tableClient.CreateIfNotExists();
        return tableClient;
    }
}
