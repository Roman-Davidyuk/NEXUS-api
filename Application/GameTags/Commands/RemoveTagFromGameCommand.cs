using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.GameTags.Exceptions;
using Domain.Games;
using Domain.GameTags;
using Domain.Tags;
using MediatR;

namespace Application.GameTags.Commands;

public record RemoveTagFromGameCommand : IRequest<Result<GameTag, GameTagExceptions>>
{
    public required Guid GameId { get; init; }
    public required Guid TagId { get; init; }
}

public class RemoveTagFromGameCommandHandler(IGameTagRepository gameTagRepository, IGameTagQueries gameTagQueries)
    : IRequestHandler<RemoveTagFromGameCommand, Result<GameTag, GameTagExceptions>>
{
    public async Task<Result<GameTag, GameTagExceptions>> Handle(RemoveTagFromGameCommand request, CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var tagId = new TagId(request.TagId);

        var currentLinks = await gameTagQueries.GetByGameId(gameId, cancellationToken);
        var targetLink = currentLinks.FirstOrDefault(x => x.TagId == tagId);

        if (targetLink == null)
        {
            return new GameTagNotFoundException(request.GameId, request.TagId);
        }

        try
        {
            return await gameTagRepository.Delete(targetLink, cancellationToken);
        }
        catch (Exception exception)
        {
            return new GameTagUnknownException(targetLink.Id, exception);
        }
    }
}