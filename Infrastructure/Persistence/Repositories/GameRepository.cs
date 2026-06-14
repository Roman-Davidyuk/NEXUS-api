using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Games;
using Domain.Studios;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class GameRepository(ApplicationDbContext context) : IGameRepository, IGameQueries
{
    public async Task<IReadOnlyList<Game>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Games
            .AsNoTracking()
            .Include(x => x.Developer)
            .Include(x => x.Publisher)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Game>> GetById(GameId id, CancellationToken cancellationToken)
    {
        var entity = await context.Games
            .AsNoTracking()
            .Include(x => x.Uploader)
            .Include(x => x.Developer)
            .Include(x => x.Publisher)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Game>() : Option.Some(entity);
    }

    public async Task<IReadOnlyList<Game>> SearchByTitle(string title, CancellationToken cancellationToken)
    {
        return await context.Games
            .AsNoTracking()
            .Where(x => EF.Functions.ILike(x.Title, $"%{title}%"))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Game>> GetByDeveloperId(StudioId developerId, CancellationToken cancellationToken)
    {
        return await context.Games
            .AsNoTracking()
            .Where(x => x.DeveloperId == developerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Game>> GetSummaryById(GameId id, CancellationToken cancellationToken)
    {
        var entity = await context.Games
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Game>() : Option.Some(entity);
    }

    public async Task<Option<Game>> GetByIdWithTracking(GameId id, CancellationToken cancellationToken)
    {
        var entity = await context.Games
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Game>() : Option.Some(entity);
    }

    public async Task<Game> Add(Game game, CancellationToken cancellationToken)
    {
        await context.Games.AddAsync(game, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return game;
    }

    public async Task<Game> Update(Game game, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return game;
    }

    public async Task<Game> Delete(Game game, CancellationToken cancellationToken)
    {
        context.Games.Remove(game);
        await context.SaveChangesAsync(cancellationToken);
        return game;
    }
}