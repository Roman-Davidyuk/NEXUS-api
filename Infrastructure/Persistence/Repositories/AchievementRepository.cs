using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Achievements;
using Domain.Games;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class AchievementRepository(ApplicationDbContext context) : IAchievementRepository, IAchievementQueries
{
    public async Task<IReadOnlyList<Achievement>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Achievements
            .AsNoTracking()
            .Include(x => x.Game)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Achievement>> GetById(AchievementId id, CancellationToken cancellationToken)
    {
        var entity = await context.Achievements
            .AsNoTracking()
            .Include(x => x.Game)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Achievement>() : Option.Some(entity);
    }

    public async Task<IReadOnlyList<Achievement>> GetByGameId(GameId gameId, CancellationToken cancellationToken)
    {
        return await context.Achievements
            .AsNoTracking()
            .Where(x => x.GameId == gameId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Achievement>> GetSummaryById(AchievementId id, CancellationToken cancellationToken)
    {
        var entity = await context.Achievements
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Achievement>() : Option.Some(entity);
    }

    public async Task<Option<Achievement>> GetByIdWithTracking(AchievementId id, CancellationToken cancellationToken)
    {
        var entity = await context.Achievements
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<Achievement>() : Option.Some(entity);
    }

    public async Task<Achievement> Add(Achievement achievement, CancellationToken cancellationToken)
    {
        await context.Achievements.AddAsync(achievement, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return achievement;
    }

    public async Task<Achievement> Update(Achievement achievement, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return achievement;
    }

    public async Task<Achievement> Delete(Achievement achievement, CancellationToken cancellationToken)
    {
        context.Achievements.Remove(achievement);
        await context.SaveChangesAsync(cancellationToken);
        return achievement;
    }
}