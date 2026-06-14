using Domain.Games;
using Domain.SystemRequirements;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface ISystemRequirementQueries
{
    Task<IReadOnlyList<SystemRequirement>> GetAll(CancellationToken cancellationToken);
    Task<Option<SystemRequirement>> GetById(SystemRequirementId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<SystemRequirement>> GetByGameId(GameId gameId, CancellationToken cancellationToken);
}