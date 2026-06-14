using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Games;
using Domain.Medias;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class MediaRepository(ApplicationDbContext context) : IMediaRepository, IMediaQueries
{
    public async Task<IReadOnlyList<Media>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Medias
            .AsNoTracking()
            .Include(x => x.Game)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Media>> GetById(MediaId id, CancellationToken cancellationToken)
    {
        var entity = await context.Medias
            .AsNoTracking()
            .Include(x => x.Game)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Media>() : Option.Some(entity);
    }

    public async Task<IReadOnlyList<Media>> GetByGameId(GameId gameId, CancellationToken cancellationToken)
    {
        return await context.Medias
            .AsNoTracking()
            .Where(x => x.GameId == gameId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Media>> GetByIdWithTracking(MediaId id, CancellationToken cancellationToken)
    {
        var entity = await context.Medias
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Media>() : Option.Some(entity);
    }

    public async Task<Media> Add(Media media, CancellationToken cancellationToken)
    {
        await context.Medias.AddAsync(media, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return media;
    }

    public async Task<Media> Update(Media media, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return media;
    }

    public async Task<Media> Delete(Media media, CancellationToken cancellationToken)
    {
        context.Medias.Remove(media);
        await context.SaveChangesAsync(cancellationToken);
        return media;
    }
}