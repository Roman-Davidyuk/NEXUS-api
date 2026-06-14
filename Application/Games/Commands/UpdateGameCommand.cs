using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Games.Exceptions;
using Domain.Games;
using Domain.Studios;
using MediatR;

namespace Application.Games.Commands;

public record UpdateGameCommand : IRequest<Result<Game, GameExceptions>>
{
    public required Guid GameId { get; init; }
    public required string Title { get; init; }
    public required string ShortDescription { get; init; }
    public required string FullDescription { get; init; }
    public required decimal Price { get; init; }
}

public class UpdateGameCommandHandler(IGameRepository gameRepository)
    : IRequestHandler<UpdateGameCommand, Result<Game, GameExceptions>>
{
    public async Task<Result<Game, GameExceptions>> Handle(UpdateGameCommand request, CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var existingGame = await gameRepository.GetByIdWithTracking(gameId, cancellationToken);

        return await existingGame.Match<Task<Result<Game, GameExceptions>>>(
            async game => await UpdateEntity(game, request, cancellationToken),
            () => Task.FromResult<Result<Game, GameExceptions>>(new GameNotFoundException(gameId))
        );
    }

    private async Task<Result<Game, GameExceptions>> UpdateEntity(Game game, UpdateGameCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var updated = Game.New(
                game.Id, game.UploaderId, game.DeveloperId, game.PublisherId,
                request.Title, request.ShortDescription, request.FullDescription, request.Price, game.CoverImageUrl
            );
            
            if (!string.IsNullOrEmpty(game.GameBuildUrl))
            {
                updated.UpdateBuild(game.GameBuildUrl, game.Version);
            }
            updated.UpdateStatus(game.Status);

            return await gameRepository.Update(updated, cancellationToken);
        }
        catch (Exception exception)
        {
            return new GameUnknownException(game.Id, exception);
        }
    }
}