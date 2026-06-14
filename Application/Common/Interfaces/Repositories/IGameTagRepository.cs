using Domain.GameTags;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IGameTagRepository
{
    Task<Option<GameTag>> GetByIdWithTracking(GameTagId id, CancellationToken cancellationToken);
    Task<GameTag> Add(GameTag gameTag, CancellationToken cancellationToken);
    Task<GameTag> Delete(GameTag gameTag, CancellationToken cancellationToken);
}