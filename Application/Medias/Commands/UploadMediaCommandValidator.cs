using FluentValidation;

namespace Application.Medias.Commands;

public class UploadMediaCommandValidator : AbstractValidator<UploadMediaCommand>
{
    public UploadMediaCommandValidator()
    {
        RuleFor(x => x.GameId).NotEmpty();
        
        RuleFor(x => x.MediaType)
            .NotEmpty()
            .Must(type => type == "Screenshot" || type == "Video")
            .WithMessage("Media type must be either 'Screenshot' or 'Video'.");

        RuleFor(x => x.FileStream).NotNull();
        RuleFor(x => x.FileName).NotEmpty();
        RuleFor(x => x.ContentType).NotEmpty();
    }
}