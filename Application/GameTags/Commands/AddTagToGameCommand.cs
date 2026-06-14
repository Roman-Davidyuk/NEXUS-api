using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.GameTags.Exceptions;
using Domain.Games;
using Domain.GameTags;
using Domain.Tags;
using MediatR;

namespace Application.GameTags.Commands;

public record AddTagToGameCommand : IRequest<Result<GameTag, GameTagExceptions>>
{
    public required Guid GameId { get; init; }
    public required Guid TagId { get; init; }
}

public class AddTagToGameCommandHandler(
    IGameTagRepository gameTagRepository,
    IGameQueries gameQueries,
    ITagQueries tagQueries,
    IGameTagQueries gameTagQueries)
    : IRequestHandler<AddTagToGameCommand, Result<GameTag, GameTagExceptions>>
{
    public async Task<Result<GameTag, GameTagExceptions>> Handle(AddTagToGameCommand request, CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var tagId = new TagId(request.TagId);

        var gameResult = await gameQueries.GetSummaryById(gameId, cancellationToken);
        
        return await gameResult.Match<Task<Result<GameTag, GameTagExceptions>>>(
            async game =>
            {
                var tagResult = await tagQueries.GetById(tagId, cancellationToken);
                
                return await tagResult.Match<Task<Result<GameTag, GameTagExceptions>>>(
                    async tag => await CreateSingleLink(game.Id, tag.Id, cancellationToken),
                    () => Task.FromResult<Result<GameTag, GameTagExceptions>>(
                        new GameOrTagNotFoundException($"Tag with id {request.TagId} not found"))
                );
            },
            () => Task.FromResult<Result<GameTag, GameTagExceptions>>(
                new GameOrTagNotFoundException($"Game with id {request.GameId} not found"))
        );
    }

    private async Task<Result<GameTag, GameTagExceptions>> CreateSingleLink(GameId gameId, TagId tagId, CancellationToken cancellationToken)
    {
        var currentTags = await gameTagQueries.GetByGameId(gameId, cancellationToken);
        var existingLink = currentTags.FirstOrDefault(x => x.TagId == tagId);

        if (existingLink != null)
        {
            return existingLink; 
        }

        try
        {
            var entity = GameTag.New(GameTagId.New(), gameId, tagId);
            return await gameTagRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new GameTagUnknownException(GameTagId.Empty(), exception);
        }
    }
}