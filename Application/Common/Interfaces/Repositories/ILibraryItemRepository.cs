using Domain.Libraries;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface ILibraryItemRepository
{
    Task<Option<LibraryItem>> GetByIdWithTracking(LibraryItemId id, CancellationToken cancellationToken);
    Task<LibraryItem> Add(LibraryItem item, CancellationToken cancellationToken);
    Task<LibraryItem> Update(LibraryItem item, CancellationToken cancellationToken);
    Task<LibraryItem> Delete(LibraryItem item, CancellationToken cancellationToken);
}