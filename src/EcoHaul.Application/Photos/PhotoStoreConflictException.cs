namespace EcoHaul.Application.Photos;

public sealed class PhotoStoreConflictException(string blobName)
    : Exception($"The blob '{blobName}' was changed or already exists.")
{
    public string BlobName { get; } = blobName;
}