using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Achievements.Exceptions;
using Domain.Achievements;
using MediatR;

namespace Application.Achievements.Commands;

public record UpdateAchievementCommand : IRequest<Result<Achievement, AchievementExceptions>>
{
    public required Guid AchievementId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public bool IsHidden { get; init; }
}

public class UpdateAchievementCommandHandler(IAchievementRepository achievementRepository)
    : IRequestHandler<UpdateAchievementCommand, Result<Achievement, AchievementExceptions>>
{
    public async Task<Result<Achievement, AchievementExceptions>> Handle(UpdateAchievementCommand request, CancellationToken cancellationToken)
    {
        var achievementId = new AchievementId(request.AchievementId);
        var existingAchievement = await achievementRepository.GetByIdWithTracking(achievementId, cancellationToken);

        return await existingAchievement.Match<Task<Result<Achievement, AchievementExceptions>>>(
            async achievement => await UpdateEntity(achievement, request.Title, request.Description, request.IsHidden, cancellationToken),
            () => Task.FromResult<Result<Achievement, AchievementExceptions>>(new AchievementNotFoundException(achievementId))
        );
    }

    private async Task<Result<Achievement, AchievementExceptions>> UpdateEntity(
        Achievement achievement, string title, string description, bool isHidden, CancellationToken cancellationToken)
    {
        try
        {
            var updatedAchievement = Achievement.New(
                achievement.Id, 
                achievement.GameId, 
                title, 
                description, 
                achievement.IconUrl, 
                isHidden);
            
            return await achievementRepository.Update(updatedAchievement, cancellationToken);
        }
        catch (Exception exception)
        {
            return new AchievementUnknownException(achievement.Id, exception);
        }
    }
}