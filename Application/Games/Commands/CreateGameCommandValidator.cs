using FluentValidation;

namespace Application.Games.Commands;

public class CreateGameCommandValidator : AbstractValidator<CreateGameCommand>
{
    public CreateGameCommandValidator()
    {
        RuleFor(x => x.UploaderId)
            .NotEmpty().WithMessage("Uploader ID is required.");
            
        RuleFor(x => x.DeveloperId)
            .NotEmpty().WithMessage("Developer Studio ID is required.");
            
        RuleFor(x => x.PublisherId)
            .NotEmpty().WithMessage("Publisher Studio ID is required.");
        
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Game title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");
            
        RuleFor(x => x.ShortDescription)
            .NotEmpty().WithMessage("Short description is required.")
            .MaximumLength(500).WithMessage("Short description must not exceed 500 characters.");
            
        RuleFor(x => x.FullDescription)
            .NotEmpty().WithMessage("Full description is required.");
            
        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.");

        RuleFor(x => x.FileName)
            .NotEmpty()
            .When(x => x.CoverImageStream != null)
            .WithMessage("File name is required when cover image is uploaded.");
            
        RuleFor(x => x.ContentType)
            .NotEmpty()
            .When(x => x.CoverImageStream != null)
            .Must(x => x != null && x.StartsWith("image/"))
            .WithMessage("Cover file must be an image.");
    }
}