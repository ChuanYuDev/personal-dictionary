using Infrastructure.Persistence;
using Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace DictionaryApi.Tests.Integration.Infrastructure;

public class AzureBlobStorageTests
{
    private readonly AzureBlobStorage _azureBlobStorage;
    
    public AzureBlobStorageTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<AzureBlobStorageTests>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var logger = NullLogger<AzureBlobStorage>.Instance;

        _azureBlobStorage = new AzureBlobStorage(configuration, logger);
    }

    [Fact]
    public async Task UploadAsync_ThenDownloadAsync_ShouldReturnOriginalContent()
    {
        string? path = null;
        const string blobContainerName = "test-container";
        const string blobName = "test-blob";

        try
        {
            byte[] bytes = [1, 2, 3, 4, 5];
            var stream = new MemoryStream(bytes);

            await _azureBlobStorage.UploadAsync(blobContainerName, blobName, stream);
            path = DictionaryDbManager.GetDbPath(Guid.NewGuid());

            var downloaded = await _azureBlobStorage.DownloadToAsync(blobContainerName, blobName, path);

            Assert.True(downloaded);

            var content = await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken);
            Assert.Equal(bytes, content);
        }
        finally
        {
            if (path is not null) File.Delete(path);
            await _azureBlobStorage.DeleteAsync(blobContainerName, blobName);
        }
    }
}