using EcoHaul.Application.Abstractions.Messaging;
using EcoHaul.Application.Persistence;
using EcoHaul.Application.Pickups;
using EcoHaul.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace EcoHaul.Application.Photos;

internal sealed class ReplacePhotoCommandHandler(IEcoHaulDbContext db, IPhotoStore photos)
    : ICommandHandler<ReplacePhotoCommand>
{
    public async Task<Result> Handle(ReplacePhotoCommand command, CancellationToken cancellationToken)
    {
        var found = await PickupExecution.Find(db, command.PickupId, command.CustomerId, cancellationToken);
        if (found.IsFailure)
        {
            return Result.Failure(found.Error);
        }
        
        var photo = await db.LoadPhotos.FirstOrDefaultAsync(
            item => item.Id == command.PhotoId && item.PickupId == command.PickupId,
            cancellationToken);
        
        if (photo is null)
        {
            return Result.Failure(PhotoErrors.NotFound(command.PhotoId));
        }
        
        if (command.ContentType.Length is 0 or > 100)
        {
            return Result.Failure(PhotoErrors.Invalid("Content type must be 1 to 100 characters."));
        }
        
        if (string.IsNullOrEmpty(photo.ETag) || photo.ETag != command.ETag)
        {
            return Result.Failure(PhotoErrors.Conflict("The photo ETag does not match."));
        }
        
        IPhotoStore.StoredPhoto stored;
        try
        {
            stored = await photos.ReplaceAsync(
                photo.BlobName,
                command.ContentType,
                command.Content,
                photo.ETag,
                cancellationToken);
        }
        catch (PhotoStoreConflictException exception)
        {
            return Result.Failure(PhotoErrors.Conflict(exception.Message));
        }
        
        if (stored.ETag.Length > 64)
        {
            return Result.Failure(PhotoErrors.Invalid("Blob ETag is longer than 64 characters."));
        }
        
        photo.ContentType = stored.ContentType;
        photo.ETag = stored.ETag;
        photo.Size = stored.Size;
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}