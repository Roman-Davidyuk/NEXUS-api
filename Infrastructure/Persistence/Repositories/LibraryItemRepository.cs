using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Games;
using Domain.Libraries;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class LibraryItemRepository(ApplicationDbContext context) : ILibraryItemRepository, ILibraryItemQueries
{
    public async Task<IReadOnlyList<LibraryItem>> GetAll(CancellationToken cancellationToken)
    {
        return await context.LibraryItems
            .AsNoTracking()
            .Include(x => x.Game)
            .Include(x => x.User)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<LibraryItem>> GetById(LibraryItemId id, CancellationToken cancellationToken)
    {
        var entity = await context.LibraryItems
            .AsNoTracking()
            .Include(x => x.Game)
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<LibraryItem>() : Option.Some(entity);
    }

    public async Task<IReadOnlyList<LibraryItem>> GetByUserId(UserId userId, CancellationToken cancellationToken)
    {
        return await context.LibraryItems
            .AsNoTracking()
            .Include(x => x.Game)
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<LibraryItem>> GetUserGame(UserId userId, GameId gameId, CancellationToken cancellationToken)
    {
        var entity = await context.LibraryItems
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId && x.GameId == gameId, cancellationToken);

        return entity == null ? Option.None<LibraryItem>() : Option.Some(entity);
    }

    public async Task<Option<LibraryItem>> GetByIdWithTracking(LibraryItemId id, CancellationToken cancellationToken)
    {
        var entity = await context.LibraryItems
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<LibraryItem>() : Option.Some(entity);
    }
    
    public async Task<Option<LibraryItem>> GetByUserAndGameId(UserId userId, GameId gameId, CancellationToken cancellationToken)
    {
        var entity = await context.LibraryItems
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId && x.GameId == gameId, cancellationToken);

        return entity == null ? Option.None<LibraryItem>() : Option.Some(entity);
    }

    public async Task<LibraryItem> Add(LibraryItem item, CancellationToken cancellationToken)
    {
        await context.LibraryItems.AddAsync(item, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<LibraryItem> Update(LibraryItem item, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<LibraryItem> Delete(LibraryItem item, CancellationToken cancellationToken)
    {
        context.LibraryItems.Remove(item);
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }
}