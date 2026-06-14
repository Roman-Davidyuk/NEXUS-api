using Domain.Studios;
using Domain.Users;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IStudioQueries
{
    Task<IReadOnlyList<Studio>> GetAll(CancellationToken cancellationToken);
    Task<Option<Studio>> GetById(StudioId id, CancellationToken cancellationToken);
    Task<Option<Studio>> GetByUserId(UserId userId, CancellationToken cancellationToken);
    Task<Option<Studio>> GetSummaryById(StudioId id, CancellationToken cancellationToken);
}