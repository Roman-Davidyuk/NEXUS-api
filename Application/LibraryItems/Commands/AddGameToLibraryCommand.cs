using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.LibraryItems.Exceptions;
using Domain.Games;
using Domain.Libraries;
using Domain.Users;
using MediatR;

namespace Application.LibraryItems.Commands;

public record AddGameToLibraryCommand : IRequest<Result<LibraryItem, LibraryItemExceptions>>
{
    public required Guid UserId { get; init; }
    public required Guid GameId { get; init; }
}

public class AddGameToLibraryCommandHandler(
    ILibraryItemRepository libraryRepository,
    ILibraryItemQueries libraryQueries)
    : IRequestHandler<AddGameToLibraryCommand, Result<LibraryItem, LibraryItemExceptions>>
{
    public async Task<Result<LibraryItem, LibraryItemExceptions>> Handle(AddGameToLibraryCommand request, CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        var gameId = new GameId(request.GameId);


        var existingItem = await libraryQueries.GetByUserAndGameId(userId, gameId, cancellationToken);

        return await existingItem.Match<Task<Result<LibraryItem, LibraryItemExceptions>>>(
            item => Task.FromResult<Result<LibraryItem, LibraryItemExceptions>>(new GameAlreadyInLibraryException(request.UserId, request.GameId)),
            async () => await CreateEntity(userId, gameId, cancellationToken)
        );
    }

    private async Task<Result<LibraryItem, LibraryItemExceptions>> CreateEntity(UserId userId, GameId gameId, CancellationToken cancellationToken)
    {
        try
        {
            var entity = LibraryItem.New(LibraryItemId.New(), userId, gameId);
            return await libraryRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new LibraryItemUnknownException(LibraryItemId.Empty(), exception);
        }
    }
}