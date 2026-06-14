using Domain.Studios;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IStudioRepository
{
    Task<Option<Studio>> GetByIdWithTracking(StudioId id, CancellationToken cancellationToken);
    Task<Studio> Add(Studio studio, CancellationToken cancellationToken);
    Task<Studio> Update(Studio studio, CancellationToken cancellationToken);
    Task<Studio> Delete(Studio studio, CancellationToken cancellationToken);
}