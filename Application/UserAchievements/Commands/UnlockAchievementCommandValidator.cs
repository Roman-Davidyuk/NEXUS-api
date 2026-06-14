using FluentValidation;

namespace Application.UserAchievements.Commands;

public class UnlockAchievementCommandValidator : AbstractValidator<UnlockAchievementCommand>
{
    public UnlockAchievementCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.AchievementId).NotEmpty();
    }
}