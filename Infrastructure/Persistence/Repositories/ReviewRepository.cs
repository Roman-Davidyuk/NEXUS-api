using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Games;
using Domain.Reviews;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class ReviewRepository(ApplicationDbContext context) : IReviewRepository, IReviewQueries
{
    public async Task<IReadOnlyList<Review>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Reviews
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Game)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Review>> GetById(ReviewId id, CancellationToken cancellationToken)
    {
        var entity = await context.Reviews
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Game)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Review>() : Option.Some(entity);
    }

    public async Task<IReadOnlyList<Review>> GetByGameId(GameId gameId, CancellationToken cancellationToken)
    {
        return await context.Reviews
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.GameId == gameId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Review>> GetByUserId(UserId userId, CancellationToken cancellationToken)
    {
        return await context.Reviews
            .AsNoTracking()
            .Include(x => x.Game)
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Review>> GetByIdWithTracking(ReviewId id, CancellationToken cancellationToken)
    {
        var entity = await context.Reviews
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Review>() : Option.Some(entity);
    }
    
    public async Task<Option<Review>> GetByUserAndGameId(UserId userId, GameId gameId, CancellationToken cancellationToken)
    {
        var entity = await context.Reviews
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId && x.GameId == gameId, cancellationToken);

        return entity == null ? Option.None<Review>() : Option.Some(entity);
    }

    public async Task<Review> Add(Review review, CancellationToken cancellationToken)
    {
        await context.Reviews.AddAsync(review, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return review;
    }

    public async Task<Review> Update(Review review, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return review;
    }

    public async Task<Review> Delete(Review review, CancellationToken cancellationToken)
    {
        context.Reviews.Remove(review);
        await context.SaveChangesAsync(cancellationToken);
        return review;
    }
}