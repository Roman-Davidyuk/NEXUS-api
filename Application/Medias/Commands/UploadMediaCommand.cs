using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Medias.Exceptions;
using Application.Services.S3;
using Domain.Games;
using Domain.Medias;
using MediatR;

namespace Application.Medias.Commands;

public record UploadMediaCommand : IRequest<Result<Media, MediaExceptions>>
{
    public required Guid GameId { get; init; }
    public required string MediaType { get; init; }
    public required Stream FileStream { get; init; }
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
}

public class UploadMediaCommandHandler(
    IMediaRepository mediaRepository,
    IGameQueries gameQueries,
    IS3FileService s3FileService)
    : IRequestHandler<UploadMediaCommand, Result<Media, MediaExceptions>>
{
    public async Task<Result<Media, MediaExceptions>> Handle(UploadMediaCommand request, CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var gameResult = await gameQueries.GetSummaryById(gameId, cancellationToken);

        return await gameResult.Match<Task<Result<Media, MediaExceptions>>>(
            async game => await ProcessUpload(game.Id, request, cancellationToken),
            () => Task.FromResult<Result<Media, MediaExceptions>>(new GameForMediaNotFoundException(request.GameId))
        );
    }

    private async Task<Result<Media, MediaExceptions>> ProcessUpload(
        GameId gameId, UploadMediaCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var folder = request.MediaType == "Video" ? "videos" : "screenshots";
            var uniqueName = $"games/media/{folder}/{Guid.NewGuid()}_{request.FileName}";
            
            var url = await s3FileService.UploadAsync(request.FileStream, uniqueName, request.ContentType, cancellationToken);

            var entity = Media.New(MediaId.New(), gameId, request.MediaType, url);
            return await mediaRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new MediaUnknownException(MediaId.Empty(), exception);
        }
    }
}