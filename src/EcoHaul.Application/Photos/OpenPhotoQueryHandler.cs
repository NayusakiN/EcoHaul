using EcoHaul.Application.Abstractions.Messaging;
using EcoHaul.Application.Persistence;
using EcoHaul.Application.Pickups;
using EcoHaul.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace EcoHaul.Application.Photos;

internal sealed class OpenPhotoQueryHandler(IEcoHaulDbContext db, IPhotoStore photos)
    : IQueryHandler<OpenPhotoCommand, string>
{
    public async Task<Result<string>> Handle(OpenPhotoCommand query, CancellationToken cancellationToken)
    {
        var found = await PickupExecution.Find(db, query.PickupId, query.CustomerId, cancellationToken);
        if (found.IsFailure)
        {
            return Result.Failure<string>(found.Error);
        }
        
        
        var photo = await db.LoadPhotos.AsNoTracking().FirstOrDefaultAsync(
            item => item.Id == query.PhotoId && item.PickupId == query.PickupId,
            cancellationToken);
        
        if (photo is null)
        {
            return Result.Failure<string>(PhotoErrors.NotFound(query.PhotoId));
        }
        
        var url = await photos.OpenReadUrlAsync(photo.BlobName, cancellationToken);
        return url;
    }
}