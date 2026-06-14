using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Games.Exceptions;
using Domain.Games;
using MediatR;

namespace Application.Games.Commands;

public record UpdateGameStatusCommand : IRequest<Result<Game, GameExceptions>>
{
    public required Guid GameId { get; init; }
    public required string Status { get; init; }
}

public class UpdateGameStatusCommandHandler(IGameRepository gameRepository)
    : IRequestHandler<UpdateGameStatusCommand, Result<Game, GameExceptions>>
{
    public async Task<Result<Game, GameExceptions>> Handle(UpdateGameStatusCommand request, CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        
        var existingGame = await gameRepository.GetByIdWithTracking(gameId, cancellationToken);

        return await existingGame.Match<Task<Result<Game, GameExceptions>>>(
            async game => await UpdateEntityStatus(game, request, cancellationToken),
            () => Task.FromResult<Result<Game, GameExceptions>>(new GameNotFoundException(gameId))
        );
    }

    private async Task<Result<Game, GameExceptions>> UpdateEntityStatus(Game game, UpdateGameStatusCommand request, CancellationToken cancellationToken)
    {
        try
        {
            game.UpdateStatus(request.Status);

            return await gameRepository.Update(game, cancellationToken);
        }
        catch (Exception exception)
        {
            return new GameUnknownException(game.Id, exception);
        }
    }
}