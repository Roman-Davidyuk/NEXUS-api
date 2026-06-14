using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Achievements.Exceptions;
using Application.Services.S3;
using Domain.Achievements;
using FluentValidation;
using MediatR;

namespace Application.Achievements.Commands;

public record DeleteAchievementCommand : IRequest<Result<Achievement, AchievementExceptions>>
{
    public required Guid AchievementId { get; init; }
}

public class DeleteAchievementCommandHandler(
    IAchievementRepository achievementRepository,
    IAchievementQueries achievementQueries,
    IS3FileService s3FileService)
    : IRequestHandler<DeleteAchievementCommand, Result<Achievement, AchievementExceptions>>
{
    public async Task<Result<Achievement, AchievementExceptions>> Handle(DeleteAchievementCommand request, CancellationToken cancellationToken)
    {
        var achievementId = new AchievementId(request.AchievementId);
        var existingAchievement = await achievementQueries.GetById(achievementId, cancellationToken);

        return await existingAchievement.Match<Task<Result<Achievement, AchievementExceptions>>>(
            async achievement => await DeleteEntity(achievement, cancellationToken),
            () => Task.FromResult<Result<Achievement, AchievementExceptions>>(new AchievementNotFoundException(achievementId))
        );
    }

    private async Task<Result<Achievement, AchievementExceptions>> DeleteEntity(Achievement achievement, CancellationToken cancellationToken)
    {
        try
        {
            if (!string.IsNullOrEmpty(achievement.IconUrl))
            {
                var fileName = GetFileNameFromUrl(achievement.IconUrl);
                if (!string.IsNullOrEmpty(fileName))
                {
                    await s3FileService.DeleteAsync(fileName, cancellationToken);
                }
            }

            return await achievementRepository.Delete(achievement, cancellationToken);
        }
        catch (Exception exception)
        {
            return new AchievementUnknownException(achievement.Id, exception);
        }
    }

    private string? GetFileNameFromUrl(string url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return Path.GetFileName(uri.LocalPath);
        }
        return null;
    }
}