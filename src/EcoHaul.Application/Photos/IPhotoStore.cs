namespace EcoHaul.Application.Photos;

public interface IPhotoStore
{
    public sealed record StoredPhoto(string BlobName, string ContentType, long Size, string ETag);
    public interface IPhotoStore
    {
        Task<StoredPhoto> UploadAsync(string blobName, string contentType, Stream content, CancellationToken cancellationToken);
        Task<StoredPhoto> ReplaceAsync(string blobName, string contentType, Stream content, string etag, CancellationToken cancellationToken);
        Task<string> OpenReadUrlAsync(string blobName, CancellationToken cancellationToken);
        Task DeleteAsync(string blobName, CancellationToken cancellationToken);
    }
}