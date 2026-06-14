using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Friendships;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class FriendshipRepository(ApplicationDbContext context) : IFriendshipRepository, IFriendshipQueries
{
    public async Task<IReadOnlyList<Friendship>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Friendships
            .AsNoTracking()
            .Include(x => x.Requester)
            .Include(x => x.Addressee)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Friendship>> GetById(FriendshipId id, CancellationToken cancellationToken)
    {
        var entity = await context.Friendships
            .AsNoTracking()
            .Include(x => x.Requester)
            .Include(x => x.Addressee)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Friendship>() : Option.Some(entity);
    }

    public async Task<IReadOnlyList<Friendship>> GetByUserId(UserId userId, CancellationToken cancellationToken)
    {
        return await context.Friendships
            .AsNoTracking()
            .Include(x => x.Requester)
            .Include(x => x.Addressee)
            .Where(x => x.RequesterId == userId || x.AddresseeId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Friendship>> GetBetweenUsers(UserId userId1, UserId userId2, CancellationToken cancellationToken)
    {
        var entity = await context.Friendships
            .AsNoTracking()
            .FirstOrDefaultAsync(x => 
                (x.RequesterId == userId1 && x.AddresseeId == userId2) || 
                (x.RequesterId == userId2 && x.AddresseeId == userId1), 
                cancellationToken);

        return entity == null ? Option.None<Friendship>() : Option.Some(entity);
    }

    public async Task<Option<Friendship>> GetByIdWithTracking(FriendshipId id, CancellationToken cancellationToken)
    {
        var entity = await context.Friendships
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Friendship>() : Option.Some(entity);
    }

    public async Task<Friendship> Add(Friendship friendship, CancellationToken cancellationToken)
    {
        await context.Friendships.AddAsync(friendship, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return friendship;
    }

    public async Task<Friendship> Update(Friendship friendship, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return friendship;
    }

    public async Task<Friendship> Delete(Friendship friendship, CancellationToken cancellationToken)
    {
        context.Friendships.Remove(friendship);
        await context.SaveChangesAsync(cancellationToken);
        return friendship;
    }
}