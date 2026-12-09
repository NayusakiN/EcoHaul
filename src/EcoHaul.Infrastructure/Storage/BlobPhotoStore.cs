using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using EcoHaul.Application.Photos;

namespace EcoHaul.Infrastructure.Storage;

internal sealed class BlobPhotoStore(BlobServiceClient client, string containerName) : IPhotoStore
{
    private readonly BlobContainerClient _container = client.GetBlobContainerClient(containerName);

    public Task<IPhotoStore.StoredPhoto> UploadAsync(string blobName, string contentType, Stream content, CancellationToken cancellationToken) =>
        WriteAsync(blobName, contentType, content, new BlobRequestConditions { IfNoneMatch = ETag.All }, cancellationToken);

    public Task<IPhotoStore.StoredPhoto> ReplaceAsync(string blobName, string contentType, Stream content, string etag, CancellationToken cancellationToken) =>
        WriteAsync(blobName, contentType, content, new BlobRequestConditions { IfMatch = new ETag(etag) }, cancellationToken);

    public Task<string> OpenReadUrlAsync(string blobName, CancellationToken cancellationToken)
    {
        var sas = new BlobSasBuilder
        {
            BlobContainerName = _container.Name,
            BlobName = blobName,
            Resource = "b",
            StartsOn = DateTimeOffset.UtcNow.AddMinutes(-5),
            ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(5),
            Protocol = SasProtocol.Https
        };
        sas.SetPermissions(BlobSasPermissions.Read);
        return Task.FromResult(_container.GetBlobClient(blobName).GenerateSasUri(sas).ToString());
    }

    public async Task DeleteAsync(string blobName, CancellationToken cancellationToken) =>
        await _container.GetBlobClient(blobName).DeleteIfExistsAsync(cancellationToken: cancellationToken);

    private async Task<IPhotoStore.StoredPhoto> WriteAsync(
        string blobName,
        string contentType,
        Stream content,
        BlobRequestConditions conditions,
        CancellationToken cancellationToken)
    {
        if (content.CanSeek)
        {
            content.Position = 0;
        }

        var length = content.Length;
        try
        {
            var response = await _container.GetBlobClient(blobName).UploadAsync(
                content,
                new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders { ContentType = contentType },
                    Conditions = conditions
                },
                cancellationToken);

            return new IPhotoStore.StoredPhoto(blobName, contentType, length, response.Value.ETag.ToString());
        }
        catch (RequestFailedException exception) when (exception.Status is 409 or 412)
        {
            throw new PhotoStoreConflictException(blobName);
        }
    }
}