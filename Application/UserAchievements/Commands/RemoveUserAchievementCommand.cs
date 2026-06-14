using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.UserAchievements.Exceptions;
using Domain.UserAchievements;
using MediatR;

namespace Application.UserAchievements.Commands;

public record RemoveUserAchievementCommand : IRequest<Result<UserAchievement, UserAchievementExceptions>>
{
    public required Guid UserAchievementId { get; init; }
}

public class RemoveUserAchievementCommandHandler(
    IUserAchievementRepository userAchievementRepository,
    IUserAchievementQueries userAchievementQueries)
    : IRequestHandler<RemoveUserAchievementCommand, Result<UserAchievement, UserAchievementExceptions>>
{
    public async Task<Result<UserAchievement, UserAchievementExceptions>> Handle(RemoveUserAchievementCommand request, CancellationToken cancellationToken)
    {
        var id = new UserAchievementId(request.UserAchievementId);
        var existing = await userAchievementQueries.GetById(id, cancellationToken);

        return await existing.Match<Task<Result<UserAchievement, UserAchievementExceptions>>>(
            async ua => await DeleteEntity(ua, cancellationToken),
            () => Task.FromResult<Result<UserAchievement, UserAchievementExceptions>>(new UserAchievementNotFoundException(id))
        );
    }

    private async Task<Result<UserAchievement, UserAchievementExceptions>> DeleteEntity(UserAchievement userAchievement, CancellationToken cancellationToken)
    {
        try
        {
            return await userAchievementRepository.Delete(userAchievement, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UserAchievementUnknownException(userAchievement.Id, exception);
        }
    }
}