using Domain.Achievements;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IAchievementRepository
{
    Task<Option<Achievement>> GetByIdWithTracking(AchievementId id, CancellationToken cancellationToken);
    Task<Achievement> Add(Achievement achievement, CancellationToken cancellationToken);
    Task<Achievement> Update(Achievement achievement, CancellationToken cancellationToken);
    Task<Achievement> Delete(Achievement achievement, CancellationToken cancellationToken);
}