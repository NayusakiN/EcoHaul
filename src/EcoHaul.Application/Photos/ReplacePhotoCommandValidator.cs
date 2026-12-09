using FluentValidation;

namespace EcoHaul.Application.Photos;

public sealed class ReplacePhotoCommandValidator : AbstractValidator<ReplacePhotoCommand>
{
    public ReplacePhotoCommandValidator()
    {
        RuleFor(command => command.PickupId).NotEmpty();
        RuleFor(command => command.PhotoId).NotEmpty();
        RuleFor(command => command.CustomerId).NotEmpty();
        RuleFor(command => command.ETag).NotEmpty().MaximumLength(64);
        RuleFor(command => command.FileName).NotEmpty().MaximumLength(255);
        RuleFor(command => command.ContentType).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Content).NotNull();
    }
}