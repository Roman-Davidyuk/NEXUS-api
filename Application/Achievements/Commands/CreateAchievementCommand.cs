using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Achievements.Exceptions;
using Application.Services.S3;
using Domain.Achievements;
using Domain.Games;
using FluentValidation;
using MediatR;

namespace Application.Achievements.Commands;

public record CreateAchievementCommand : IRequest<Result<Achievement, AchievementExceptions>>
{
    public required Guid GameId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public bool IsHidden { get; init; }
    public Stream? IconFile { get; init; }
    public string? FileName { get; init; }
    public string? ContentType { get; init; }
}

public class CreateAchievementCommandHandler(
    IAchievementRepository achievementRepository,
    IGameQueries gameQueries,
    IS3FileService s3FileService)
    : IRequestHandler<CreateAchievementCommand, Result<Achievement, AchievementExceptions>>
{
    public async Task<Result<Achievement, AchievementExceptions>> Handle(CreateAchievementCommand request, CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var gameResult = await gameQueries.GetSummaryById(gameId, cancellationToken);

        return await gameResult.Match<Task<Result<Achievement, AchievementExceptions>>>(
            async game => await CreateEntity(
                game.Id, request.Title, request.Description, request.IsHidden, 
                request.IconFile, request.FileName, request.ContentType, cancellationToken),
            () => Task.FromResult<Result<Achievement, AchievementExceptions>>(new GameForAchievementNotFoundException(request.GameId))
        );
    }

    private async Task<Result<Achievement, AchievementExceptions>> CreateEntity(
        GameId gameId, string title, string description, bool isHidden, 
        Stream? iconFile, string? fileName, string? contentType, CancellationToken cancellationToken)
    {
        try
        {
            string iconUrl = string.Empty;
            
            if (iconFile is not null && !string.IsNullOrWhiteSpace(fileName))
            {
                var fileNameWithGuid = $"{Guid.NewGuid()}_{fileName}";
                var finalContentType = contentType ?? "application/octet-stream";

                iconUrl = await s3FileService.UploadAsync(iconFile, fileNameWithGuid, finalContentType, cancellationToken);
            }

            var entity = Achievement.New(AchievementId.New(), gameId, title, description, iconUrl, isHidden);
            return await achievementRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new AchievementUnknownException(AchievementId.Empty(), exception);
        }
    }
}