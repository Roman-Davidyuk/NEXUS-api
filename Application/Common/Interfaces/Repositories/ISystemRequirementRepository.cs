using Domain.SystemRequirements;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface ISystemRequirementRepository
{
    Task<Option<SystemRequirement>> GetByIdWithTracking(SystemRequirementId id, CancellationToken cancellationToken);
    Task<SystemRequirement> Add(SystemRequirement requirement, CancellationToken cancellationToken);
    Task<SystemRequirement> Update(SystemRequirement requirement, CancellationToken cancellationToken);
    Task<SystemRequirement> Delete(SystemRequirement requirement, CancellationToken cancellationToken);
}