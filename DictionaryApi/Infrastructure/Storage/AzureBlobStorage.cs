using Azure;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Storage;

public class AzureBlobStorage
{
    private readonly ILogger<AzureBlobStorage> _logger;
    private readonly string _connectionString;

    public AzureBlobStorage(IConfiguration configuration, ILogger<AzureBlobStorage> logger)
    {
        _logger = logger;
        _connectionString = configuration.GetConnectionString("AzureStorageConnection") ?? throw new InvalidOperationException("Azure storage connection string is missing.");
    }

    public async Task UploadAsync(string blobContainerName, string blobName, Stream stream)
    {
        var blobClient = await GetBlobClient(blobContainerName, blobName);

        await blobClient.UploadAsync(stream, overwrite: true);
    }

    public async Task<bool> DownloadToAsync(string blobContainerName, string blobName, string path)
    {
        var blobClient = await GetBlobClient(blobContainerName, blobName);

        try
        {
            await blobClient.DownloadToAsync(path);
            return true;
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Fail to download an Azure blob.");
            File.Delete(path);
            return false;
        }
    }

    public async Task DeleteAsync(string blobContainerName, string blobName)
    {
        var blobClient = await GetBlobClient(blobContainerName, blobName);

        await blobClient.DeleteIfExistsAsync();
    }

    private async Task<BlobContainerClient> GetBlobContainerClient(string blobContainerName)
    {
        var blobContainerClient = new BlobContainerClient(_connectionString, blobContainerName);
        await blobContainerClient.CreateIfNotExistsAsync();
        return blobContainerClient;
    }

    private async Task<BlobClient> GetBlobClient(string blobContainerName, string blobName)
    {
        var blobContainerClient = await GetBlobContainerClient(blobContainerName);
        return blobContainerClient.GetBlobClient(blobName);
    }
}