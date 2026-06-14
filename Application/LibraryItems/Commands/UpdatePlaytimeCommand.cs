using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.LibraryItems.Exceptions;
using Domain.Libraries;
using MediatR;

namespace Application.LibraryItems.Commands;

public record UpdatePlaytimeCommand : IRequest<Result<LibraryItem, LibraryItemExceptions>>
{
    public required Guid LibraryItemId { get; init; }
    public required int AddedMinutes { get; init; } 
}

public class UpdatePlaytimeCommandHandler(ILibraryItemRepository libraryRepository)
    : IRequestHandler<UpdatePlaytimeCommand, Result<LibraryItem, LibraryItemExceptions>>
{
    public async Task<Result<LibraryItem, LibraryItemExceptions>> Handle(UpdatePlaytimeCommand request, CancellationToken cancellationToken)
    {
        var itemId = new LibraryItemId(request.LibraryItemId);
        var existingItem = await libraryRepository.GetByIdWithTracking(itemId, cancellationToken);

        return await existingItem.Match<Task<Result<LibraryItem, LibraryItemExceptions>>>(
            async item => await UpdateEntity(item, request.AddedMinutes, cancellationToken),
            () => Task.FromResult<Result<LibraryItem, LibraryItemExceptions>>(new LibraryItemNotFoundException(itemId))
        );
    }

    private async Task<Result<LibraryItem, LibraryItemExceptions>> UpdateEntity(LibraryItem item, int addedMinutes, CancellationToken cancellationToken)
    {
        try
        {
            item.AddPlaytime(addedMinutes);
            return await libraryRepository.Update(item, cancellationToken);
        }
        catch (Exception exception)
        {
            return new LibraryItemUnknownException(item.Id, exception);
        }
    }
}