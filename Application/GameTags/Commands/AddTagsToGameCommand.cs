using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.GameTags.Exceptions;
using Domain.Games;
using Domain.GameTags;
using Domain.Tags;
using MediatR;

namespace Application.GameTags.Commands;

public record AddTagsToGameCommand : IRequest<Result<IReadOnlyList<GameTag>, GameTagExceptions>>
{
    public required Guid GameId { get; init; }
    public required List<Guid> TagIds { get; init; }
}

public class AddTagsToGameCommandHandler(
    IGameTagRepository gameTagRepository,
    IGameQueries gameQueries,
    ITagQueries tagQueries,
    IGameTagQueries gameTagQueries)
    : IRequestHandler<AddTagsToGameCommand, Result<IReadOnlyList<GameTag>, GameTagExceptions>>
{
    public async Task<Result<IReadOnlyList<GameTag>, GameTagExceptions>> Handle(AddTagsToGameCommand request, CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var gameResult = await gameQueries.GetSummaryById(gameId, cancellationToken);
        
        return await gameResult.Match<Task<Result<IReadOnlyList<GameTag>, GameTagExceptions>>>(
            async game => await ProcessAddingTags(game.Id, request.TagIds, cancellationToken),
            () => Task.FromResult<Result<IReadOnlyList<GameTag>, GameTagExceptions>>(
                new GameOrTagNotFoundException($"Game with id {request.GameId} not found"))
        );
    }

    private async Task<Result<IReadOnlyList<GameTag>, GameTagExceptions>> ProcessAddingTags(
        GameId gameId, List<Guid> tagIds, CancellationToken cancellationToken)
    {
        var currentLinks = await gameTagQueries.GetByGameId(gameId, cancellationToken);
        var currentTagIds = currentLinks.Select(x => x.TagId.Value).ToHashSet();
        var addedLinks = new List<GameTag>();

        try
        {
            foreach (var tagGuid in tagIds.Distinct())
            {
                if (currentTagIds.Contains(tagGuid))
                    continue;

                var tagId = new TagId(tagGuid);
                var tagResult = await tagQueries.GetById(tagId, cancellationToken);
                
                await tagResult.Match(
                    async tag =>
                    {
                        var entity = GameTag.New(GameTagId.New(), gameId, tag.Id);
                        await gameTagRepository.Add(entity, cancellationToken);
                        addedLinks.Add(entity);
                    },
                    () => Task.CompletedTask
                );
            }

            return addedLinks.AsReadOnly();
        }
        catch (Exception exception)
        {
            return new GameTagUnknownException(GameTagId.Empty(), exception);
        }
    }
}