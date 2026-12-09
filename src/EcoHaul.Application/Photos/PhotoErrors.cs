using EcoHaul.SharedKernel;

namespace EcoHaul.Application.Photos;

public static class PhotoErrors
{
    public static Error NotFound(Guid photoId) => Error.NotFound(
        "Photos.NotFound",
        $"The photo with Id = '{photoId}' was not found.");
    public static Error Conflict(string description) => Error.Conflict(
        "Photos.Conflict",
        description);
    public static Error Invalid(string description) => Error.Problem(
        "Photos.Invalid",
        description);
}