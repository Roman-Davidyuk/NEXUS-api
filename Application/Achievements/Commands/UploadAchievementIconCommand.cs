using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Achievements.Exceptions;
using Application.Services.S3;
using Domain.Achievements;
using FluentValidation;
using MediatR;

namespace Application.Achievements.Commands;

public record UploadAchievementIconCommand : IRequest<Result<Achievement, AchievementExceptions>>
{
    public required Guid AchievementId { get; init; }
    public required Stream IconFile { get; init; }
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
}

public class UploadAchievementIconCommandHandler(
    IAchievementRepository achievementRepository,
    IAchievementQueries achievementQueries,
    IS3FileService s3FileService)
    : IRequestHandler<UploadAchievementIconCommand, Result<Achievement, AchievementExceptions>>
{
    public async Task<Result<Achievement, AchievementExceptions>> Handle(UploadAchievementIconCommand request, CancellationToken cancellationToken)
    {
        var achievementId = new AchievementId(request.AchievementId);
        var existingAchievement = await achievementRepository.GetByIdWithTracking(achievementId, cancellationToken);

        return await existingAchievement.Match<Task<Result<Achievement, AchievementExceptions>>>(
            async a => await UpdateIcon(a, request.IconFile, request.FileName, request.ContentType, cancellationToken),
            () => Task.FromResult<Result<Achievement, AchievementExceptions>>(new AchievementNotFoundException(achievementId)));
    }

    private async Task<Result<Achievement, AchievementExceptions>> UpdateIcon(
        Achievement achievement, Stream iconStream, string fileName, string contentType, CancellationToken cancellationToken)
    {
        try
        {
            if (!string.IsNullOrEmpty(achievement.IconUrl))
            {
                var oldFileName = GetFileNameFromUrl(achievement.IconUrl);
                if (!string.IsNullOrEmpty(oldFileName))
                {
                    await s3FileService.DeleteAsync(oldFileName, cancellationToken);
                }
            }
            
            var newFileNameWithGuid = $"{Guid.NewGuid()}_{fileName}";
            var newUrl = await s3FileService.UploadAsync(iconStream, newFileNameWithGuid, contentType, cancellationToken);

            var updatedAchievement = Achievement.New(achievement.Id, achievement.GameId, achievement.Title, achievement.Description, newUrl, achievement.IsHidden);

            return await achievementRepository.Update(updatedAchievement, cancellationToken);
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

