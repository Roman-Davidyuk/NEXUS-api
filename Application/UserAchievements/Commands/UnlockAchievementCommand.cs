using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.UserAchievements.Exceptions;
using Domain.Achievements;
using Domain.UserAchievements;
using Domain.Users;
using MediatR;

namespace Application.UserAchievements.Commands;

public record UnlockAchievementCommand : IRequest<Result<UserAchievement, UserAchievementExceptions>>
{
    public required Guid UserId { get; init; }
    public required Guid AchievementId { get; init; }
}

public class UnlockAchievementCommandHandler(
    IUserAchievementRepository userAchievementRepository,
    IUserAchievementQueries userAchievementQueries)
    : IRequestHandler<UnlockAchievementCommand, Result<UserAchievement, UserAchievementExceptions>>
{
    public async Task<Result<UserAchievement, UserAchievementExceptions>> Handle(UnlockAchievementCommand request, CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        var achievementId = new AchievementId(request.AchievementId);
        
        var existingRecord = await userAchievementQueries.GetByUserAndAchievementId(userId, achievementId, cancellationToken);

        return await existingRecord.Match<Task<Result<UserAchievement, UserAchievementExceptions>>>(
            ua => Task.FromResult<Result<UserAchievement, UserAchievementExceptions>>(new AchievementAlreadyUnlockedException(request.UserId, request.AchievementId)),
            async () => await CreateEntity(userId, achievementId, cancellationToken)
        );
    }

    private async Task<Result<UserAchievement, UserAchievementExceptions>> CreateEntity(UserId userId, AchievementId achievementId, CancellationToken cancellationToken)
    {
        try
        {
            var entity = UserAchievement.New(UserAchievementId.New(), userId, achievementId);
            return await userAchievementRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UserAchievementUnknownException(UserAchievementId.Empty(), exception);
        }
    }
}