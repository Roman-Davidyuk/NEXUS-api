using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Games;
using Domain.SystemRequirements;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class SystemRequirementRepository(ApplicationDbContext context) : ISystemRequirementRepository, ISystemRequirementQueries
{
    public async Task<IReadOnlyList<SystemRequirement>> GetAll(CancellationToken cancellationToken)
    {
        return await context.SystemRequirements
            .AsNoTracking()
            .Include(x => x.Game)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<SystemRequirement>> GetById(SystemRequirementId id, CancellationToken cancellationToken)
    {
        var entity = await context.SystemRequirements
            .AsNoTracking()
            .Include(x => x.Game)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<SystemRequirement>() : Option.Some(entity);
    }

    public async Task<IReadOnlyList<SystemRequirement>> GetByGameId(GameId gameId, CancellationToken cancellationToken)
    {
        return await context.SystemRequirements
            .AsNoTracking()
            .Where(x => x.GameId == gameId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<SystemRequirement>> GetByIdWithTracking(SystemRequirementId id, CancellationToken cancellationToken)
    {
        var entity = await context.SystemRequirements
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<SystemRequirement>() : Option.Some(entity);
    }

    public async Task<SystemRequirement> Add(SystemRequirement requirement, CancellationToken cancellationToken)
    {
        await context.SystemRequirements.AddAsync(requirement, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return requirement;
    }

    public async Task<SystemRequirement> Update(SystemRequirement requirement, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return requirement;
    }

    public async Task<SystemRequirement> Delete(SystemRequirement requirement, CancellationToken cancellationToken)
    {
        context.SystemRequirements.Remove(requirement);
        await context.SaveChangesAsync(cancellationToken);
        return requirement;
    }
}