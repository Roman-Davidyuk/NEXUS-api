using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Games.Exceptions;
using Application.Services.S3;
using Domain.Games;
using MediatR;

namespace Application.Games.Commands;

public record DeleteGameCommand : IRequest<Result<Game, GameExceptions>>
{
    public required Guid GameId { get; init; }
}

public class DeleteGameCommandHandler(IGameRepository gameRepository, IGameQueries gameQueries, IS3FileService s3FileService)
    : IRequestHandler<DeleteGameCommand, Result<Game, GameExceptions>>
{
    public async Task<Result<Game, GameExceptions>> Handle(DeleteGameCommand request, CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var existingGame = await gameQueries.GetById(gameId, cancellationToken);

        return await existingGame.Match<Task<Result<Game, GameExceptions>>>(
            async game => await DeleteEntity(game, cancellationToken),
            () => Task.FromResult<Result<Game, GameExceptions>>(new GameNotFoundException(gameId))
        );
    }

    private async Task<Result<Game, GameExceptions>> DeleteEntity(Game game, CancellationToken cancellationToken)
    {
        try
        {
            if (!string.IsNullOrEmpty(game.CoverImageUrl))
            {
                var fileName = Path.GetFileName(new Uri(game.CoverImageUrl).LocalPath);
                await s3FileService.DeleteAsync(fileName, cancellationToken);
            }

            return await gameRepository.Delete(game, cancellationToken);
        }
        catch (Exception exception)
        {
            return new GameUnknownException(game.Id, exception);
        }
    }
}