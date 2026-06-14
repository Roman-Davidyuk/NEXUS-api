using FluentValidation;

namespace Application.Achievements.Commands;

public class DeleteAchievementCommandValidator : AbstractValidator<DeleteAchievementCommand>
{
    public DeleteAchievementCommandValidator()
    {
        RuleFor(x => x.AchievementId).NotEmpty();
    }
}