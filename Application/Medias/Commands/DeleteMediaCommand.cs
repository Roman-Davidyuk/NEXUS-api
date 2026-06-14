using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Medias.Exceptions;
using Application.Services.S3;
using Domain.Medias;
using MediatR;

namespace Application.Medias.Commands;

public record DeleteMediaCommand : IRequest<Result<Media, MediaExceptions>>
{
    public required Guid MediaId { get; init; }
}

public class DeleteMediaCommandHandler(
    IMediaRepository mediaRepository,
    IMediaQueries mediaQueries,
    IS3FileService s3FileService)
    : IRequestHandler<DeleteMediaCommand, Result<Media, MediaExceptions>>
{
    public async Task<Result<Media, MediaExceptions>> Handle(DeleteMediaCommand request, CancellationToken cancellationToken)
    {
        var mediaId = new MediaId(request.MediaId);
        var existingMedia = await mediaQueries.GetById(mediaId, cancellationToken);

        return await existingMedia.Match<Task<Result<Media, MediaExceptions>>>(
            async media => await DeleteEntity(media, cancellationToken),
            () => Task.FromResult<Result<Media, MediaExceptions>>(new MediaNotFoundException(mediaId))
        );
    }

    private async Task<Result<Media, MediaExceptions>> DeleteEntity(Media media, CancellationToken cancellationToken)
    {
        try
        {
            if (!string.IsNullOrEmpty(media.Url))
            {
                var fileName = Path.GetFileName(new Uri(media.Url).LocalPath);
                var folder = media.MediaType == "Video" ? "videos" : "screenshots";
                var s3Key = $"games/media/{folder}/{fileName}";

                await s3FileService.DeleteAsync(s3Key, cancellationToken);
            }

            return await mediaRepository.Delete(media, cancellationToken);
        }
        catch (Exception exception)
        {
            return new MediaUnknownException(media.Id, exception);
        }
    }
}