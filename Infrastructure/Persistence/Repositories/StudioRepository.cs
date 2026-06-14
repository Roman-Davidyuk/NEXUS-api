using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Studios;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class StudioRepository(ApplicationDbContext context) : IStudioRepository, IStudioQueries
{
    public async Task<IReadOnlyList<Studio>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Studios
            .AsNoTracking()
            .Include(x => x.User)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Studio>> GetById(StudioId id, CancellationToken cancellationToken)
    {
        var entity = await context.Studios
            .AsNoTracking()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Studio>() : Option.Some(entity);
    }

    public async Task<Option<Studio>> GetByUserId(UserId userId, CancellationToken cancellationToken)
    {
        var entity = await context.Studios
            .AsNoTracking()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

        return entity == null ? Option.None<Studio>() : Option.Some(entity);
    }

    public async Task<Option<Studio>> GetSummaryById(StudioId id, CancellationToken cancellationToken)
    {
        var entity = await context.Studios
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Studio>() : Option.Some(entity);
    }

    public async Task<Option<Studio>> GetByIdWithTracking(StudioId id, CancellationToken cancellationToken)
    {
        var entity = await context.Studios
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Studio>() : Option.Some(entity);
    }

    public async Task<Studio> Add(Studio studio, CancellationToken cancellationToken)
    {
        await context.Studios.AddAsync(studio, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return studio;
    }

    public async Task<Studio> Update(Studio studio, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return studio;
    }

    public async Task<Studio> Delete(Studio studio, CancellationToken cancellationToken)
    {
        context.Studios.Remove(studio);
        await context.SaveChangesAsync(cancellationToken);
        return studio;
    }
}