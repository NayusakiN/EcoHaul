using EcoHaul.Application.Abstractions.Messaging;
using EcoHaul.Application.Persistence;
using EcoHaul.Application.Pickups;
using EcoHaul.Domain;
using EcoHaul.SharedKernel;

namespace EcoHaul.Application.Photos;

internal sealed class AddPhotoCommandHandler(IEcoHaulDbContext db, IPhotoStore photos)
    : ICommandHandler<AddPhotoCommand, Guid>
{
    public async Task<Result<Guid>> Handle(AddPhotoCommand command, CancellationToken cancellationToken)
    {
        var found = await PickupExecution.Find(db, command.PickupId, command.CustomerId, cancellationToken);
        if (found.IsFailure)
        {
            return Result.Failure<Guid>(found.Error);
        }
        
        if (command.ContentType.Length is 0 or > 100)
        {
            return Result.Failure<Guid>(PhotoErrors.Invalid("Content type must be 1 to 100 characters."));
        }
        
        var photoId = Guid.NewGuid();
        var blobName = $"{command.PickupId:N}/{photoId:N}{Extension(command.FileName)}";
        
        IPhotoStore.StoredPhoto stored;
        try
        {
            stored = await photos.UploadAsync(blobName, command.ContentType, command.Content, cancellationToken);
        }
        catch (PhotoStoreConflictException exception)
        {
            return Result.Failure<Guid>(PhotoErrors.Conflict(exception.Message));
        }
        if (stored.ETag.Length > 64)
        {
            await photos.DeleteAsync(blobName, CancellationToken.None);
            return Result.Failure<Guid>(PhotoErrors.Invalid("Blob ETag is longer than 64 characters."));
        }
        
        db.LoadPhotos.Add(new LoadPhoto
        {
            Id = photoId,
            PickupId = command.PickupId,
            BlobName = stored.BlobName,
            ContentType = stored.ContentType,
            ETag = stored.ETag,
            Size = stored.Size
        });
        
        
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await photos.DeleteAsync(blobName, CancellationToken.None);
            throw;
        }
        return photoId;
    }
    
    private static string Extension(string fileName)
    {
        var extension = Path.GetExtension(fileName);
        if (extension.Length is 0 or > 8)
        {
            return string.Empty;
        }
        foreach (var character in extension)
        {
            if (character != '.' && !char.IsAsciiLetterOrDigit(character))
            {
                return string.Empty;
            }
        }
        return extension.ToLowerInvariant();
    }
}