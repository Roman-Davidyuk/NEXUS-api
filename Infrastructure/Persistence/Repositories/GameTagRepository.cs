using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Games;
using Domain.GameTags;
using Domain.Tags;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class GameTagRepository(ApplicationDbContext context) : IGameTagRepository, IGameTagQueries
{
    public async Task<IReadOnlyList<GameTag>> GetAll(CancellationToken cancellationToken)
    {
        return await context.GameTags
            .AsNoTracking()
            .Include(x => x.Game)
            .Include(x => x.Tag)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<GameTag>> GetById(GameTagId id, CancellationToken cancellationToken)
    {
        var entity = await context.GameTags
            .AsNoTracking()
            .Include(x => x.Game)
            .Include(x => x.Tag)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<GameTag>() : Option.Some(entity);
    }

    public async Task<IReadOnlyList<GameTag>> GetByGameId(GameId gameId, CancellationToken cancellationToken)
    {
        return await context.GameTags
            .AsNoTracking()
            .Include(x => x.Tag)
            .Where(x => x.GameId == gameId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<GameTag>> GetByTagId(TagId tagId, CancellationToken cancellationToken)
    {
        return await context.GameTags
            .AsNoTracking()
            .Include(x => x.Game)
            .Where(x => x.TagId == tagId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<GameTag>> GetByIdWithTracking(GameTagId id, CancellationToken cancellationToken)
    {
        var entity = await context.GameTags
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<GameTag>() : Option.Some(entity);
    }

    public async Task<GameTag> Add(GameTag gameTag, CancellationToken cancellationToken)
    {
        await context.GameTags.AddAsync(gameTag, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return gameTag;
    }

    public async Task<GameTag> Delete(GameTag gameTag, CancellationToken cancellationToken)
    {
        context.GameTags.Remove(gameTag);
        await context.SaveChangesAsync(cancellationToken);
        return gameTag;
    }
}